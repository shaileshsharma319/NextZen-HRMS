# Database migration validation

Run `dotnet ef migrations list` and `has-pending-model-changes` before touching a database. Apply all migrations to an empty disposable PostgreSQL database, record table/index/constraint counts, then recreate a database at each supported upgrade boundary and apply the remainder. Run application bootstrap twice and compare tenant, permission, role and seed-record counts. Never squash or recreate accepted migrations to conceal drift.
