#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."
tmp=$(mktemp -d)
db=csbank_test_$(openssl rand -hex 8)
createdb "$db"
cleanup() {
    if [[ -n ${pid:-} ]]; then
        kill "$pid" 2>/dev/null || true
        wait "$pid" || true
    fi
    dropdb "$db"
    rm -rf "$tmp"
}
trap cleanup EXIT
for file in database/Schema/*.sql; do
    psql -Xq -v ON_ERROR_STOP=1 -d "$db" -f "$file"
done
psql -Xq -v ON_ERROR_STOP=1 -v app_role="${PGUSER:-$(id -un)}" -d "$db" -f database/grants.sql
openssl req -x509 -newkey rsa:2048 -nodes -days 1 -subj /CN=localhost \
    -addext 'subjectAltName=IP:127.0.0.1' -keyout "$tmp/key.pem" -out "$tmp/cert.pem" 2>/dev/null
export Kestrel__Certificates__Default__Path="$tmp/cert.pem"
export Kestrel__Certificates__Default__KeyPath="$tmp/key.pem"
export Jwt__Issuer=csbank Jwt__Audience=tests Jwt__ExpiryInMinutes=15
export Jwt__Secret=$(openssl rand -hex 32)
export Cors__Origins__0=https://client.example
export ConnectionStrings__DefaultConnection="Host=${PGHOST:-/var/run/postgresql};Port=${PGPORT:-5432};Username=${PGUSER:-$(id -un)};Database=$db"
export DOTNET_ENVIRONMENT=Production ASPNETCORE_ENVIRONMENT=Production
dotnet src/csbank.Api/bin/Debug/net10.0/csbank.Api.dll --urls 'https://127.0.0.1:0;http://127.0.0.1:0' >"$tmp/log" 2>&1 &
pid=$!
for i in {1..150}; do
    grep -q 'Application started' "$tmp/log" && break
    sleep .2
done
if ! python3 Tests/integration.py "$tmp" "$db"; then
    tail -60 "$tmp/log"
    exit 1
fi
