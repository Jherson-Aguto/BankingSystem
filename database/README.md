# PostgreSQL setup

From the repository root, use a local PostgreSQL account with database creation privileges.
Choose an unused database name. Each schema file now commits its changes. The enum definitions
are intended for a fresh database and cannot be reapplied to an existing installation.

```bash
createdb csbank
for file in database/Schema/*.sql; do
    psql -X -v ON_ERROR_STOP=1 -d csbank -f "$file" || break
done
```

No seed data is needed. Register a customer through the API.

## Runtime role

For deployment, have the database administrator provision a dedicated login without ownership,
role memberships, superuser, schema creation or database creation rights. Use a separate schema
owner to install the tables and run the following command, substituting the actual login name.

```bash
psql -X -v ON_ERROR_STOP=1 -d csbank -v app_role=csbank_app -f database/grants.sql
```

The grants add only the operations used by the repositories. They do not remove existing access.
Review inherited and PUBLIC privileges separately. Verify the runtime role can run the application
and lacks DDL, DELETE and audit modification rights before deployment.

Use a private database endpoint, verified TLS for network connections
(`SSL Mode=VerifyFull;Root Certificate=/path/to/ca.pem`), and a secret store for credentials.
Keep connection strings and query parameters out of logs. Test backups and restores before use.

Existing installations should check for duplicate or orphaned `users.user_credentials.user_id`
values before applying the new unique and foreign key constraints in schema file 006.
