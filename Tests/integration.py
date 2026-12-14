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


def customer(email, kind):
    credentials = dict(email=email, password="Demo-only-123")
    call("users", json=dict(**credentials, firstName="Test", lastName="Customer",
                            birthDate="1990-01-01", city="Manila", province="NCR",
                            country="PH", nationality="Filipino", phoneNumber="09123456789"))
    token, refresh = call("auth/login", data=credentials)["data"]
    account = call("users/accounts?currency=PHP&accountType=" + kind, token)["data"]
    return token, refresh, account


a, refresh, sender = customer("first@example.org", "Savings")
b, other_refresh, recipient = customer("second@example.org", "Checking")
call("users", a, method="PATCH", json={"id": recipient["customerId"], "city": "Cebu"})
assert call("users/me", a, method="GET")["response"]["data"]["privateInfoDto"]["city"] == "Cebu"
assert call("users/me", b, method="GET")["response"]["data"]["privateInfoDto"]["city"] == "Manila"
call("users/accounts/0", a, 400, "GET")
deposit = dict(accountNumber=sender["accountNumber"], depositValue=100)
call("deposits", b, 404, json=deposit)
call("deposits", a, 400, json={**deposit, "depositValue": 0.00001})
call("deposits", a, json=deposit)
transfer = dict(accountNumber=sender["accountNumber"], recipientAccountNumber=recipient["accountNumber"],
                transferFundValue=30)
call("transfers", b, 404, json=transfer)
call("transfers", a, 404, json={**transfer, "transferFundValue": 101})
sql("UPDATE accounts.account_details SET account_status = 'Frozen' WHERE id = '%s'" % recipient["id"])
call("transfers", a, 404, json=transfer)
sql("UPDATE accounts.account_details SET account_status = 'Active', currency = 'USD' WHERE id = '%s'" % recipient["id"])
call("transfers", a, 404, json=transfer)
sql("UPDATE accounts.account_details SET currency = 'PHP' WHERE id = '%s'" % recipient["id"])
receipt = call("transfers", a, json=transfer)["data"]
assert receipt["balanceAfter"] == 70 and "transactionDtoIn" not in receipt
for token, account, balance in [(a, sender, 70), (b, recipient, 30)]:
    accounts = call("users/accounts/1", token, method="GET")["data"]
    assert len(accounts) == 1 and accounts[0]["balance"] == balance
    path = f"histories/{account['id']}?pageNumber=1"
    assert call(path, token, method="GET")["data"][0]["balanceAfter"] == balance
    call(path, b if token == a else a, 404, "GET")
assert sql("SELECT count(*) FROM transactions.transaction_history") == "3"
path = "auth/refresh?email=first@example.org"
access, rotated = call(path, json=refresh)["data"]
assert rotated != refresh
call(path, status=401, json=refresh)
call("auth/logout", access)
call(path, status=401, json=rotated)
sql("UPDATE users.user_credentials SET expires_at = CURRENT_TIMESTAMP")
call("auth/refresh?email=second@example.org", status=401, json=other_refresh)
assert sql("SELECT count(*) FROM audit.audit_logs WHERE entity_name = 'Transaction'") == "2"
for status in (401, 429):
    call(path, status=status, json=refresh)
print("CSBank integration checks passed")
