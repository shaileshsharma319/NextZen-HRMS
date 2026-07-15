# Backup and restore guide

Create encrypted PostgreSQL custom-format backups with `pg_dump --format=custom`, separately archive uploaded documents, Data Protection keys, runtime configuration and audit exports, and record SHA-256 checksums. Restore into a new empty server with `pg_restore --clean --if-exists`, restore protected volumes with original ownership, start the application, and execute smoke and tenant-isolation tests. Record RPO and measured RTO. A backup is valid only after this restore succeeds.
