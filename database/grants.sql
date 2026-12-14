-- Run with psql -v app_role=csbank_app as the schema owner.
BEGIN;
GRANT USAGE ON SCHEMA users, accounts, transactions, audit TO :"app_role";
GRANT SELECT, INSERT ON users.customer_details, users.private_information,
    accounts.account_details, transactions.transaction_history TO :"app_role";
GRANT UPDATE (first_name, last_name, suffix, middle_initial)
    ON users.customer_details TO :"app_role";
GRANT UPDATE (email, phone_number, city, province, country, nationality, birth_date)
    ON users.private_information TO :"app_role";
GRANT SELECT, INSERT (user_id, password_hash), UPDATE (refresh_token_hash, expires_at, revoked_at)
    ON users.user_credentials TO :"app_role";
GRANT UPDATE (balance) ON accounts.account_details TO :"app_role";
GRANT INSERT ON accounts.checking_account, accounts.savings_account, audit.audit_logs TO :"app_role";
COMMIT;
