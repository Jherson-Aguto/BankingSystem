"""Run via Tests/integration.sh against an isolated database and HTTPS server."""
import re
import subprocess
import sys
from pathlib import Path

import requests

tmp = Path(sys.argv[1])
log = (tmp / "log").read_text()
https = re.search(r"https://127.0.0.1:\d+", log)[0]
http = re.search(r"http://127.0.0.1:\d+", log)[0]
client = requests.Session()
client.verify = str(tmp / "cert.pem")
client.trust_env = False


def call(path, token=None, status=200, method="POST", **kwargs):
    headers = {"Authorization": f"Bearer {token}"} if token else {}
    response = client.request(method, https + "/api/" + path, headers=headers, timeout=60, **kwargs)
    assert response.status_code == status, (path, response.status_code, response.text[:300])
    if status == 200:
        assert response.headers["X-Content-Type-Options"] == "nosniff"
        return response.json()


def sql(statement):
    return subprocess.check_output(["psql", "-XAt", "-d", sys.argv[2], "-c", statement], text=True).strip()


assert client.get(http + "/api/users/me", timeout=5).status_code == 400
for origin in ("https://client.example", "https://other.example"):
    response = client.options(https + "/api/users", headers={
        "Origin": origin, "Access-Control-Request-Method": "POST"}, timeout=5)
    assert response.headers.get("Access-Control-Allow-Origin") == (origin if "client" in origin else None)

call("users/me", status=401, method="GET")
call("users", status=400, json={})
