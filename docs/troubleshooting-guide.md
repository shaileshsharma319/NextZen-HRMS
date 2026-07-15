# Troubleshooting

- Startup failure: inspect `/health/ready`, API logs and required environment variables without printing their values.
- Migration failure: stop application writers, capture the migration/history state, repair the specific accepted migration or schema discrepancy, and retry on a restored disposable copy first.
- Login failure: verify tenant slug, active user, clock synchronization, issuer/audience and Redis connectivity.
- Upload failure: verify allow-listed signature/MIME, size limit, persistent-volume ownership and free space.
- Docker failure: run `docker compose config`, inspect health checks, and verify the fixed subnet does not overlap the host network.
- Frontend blank page: check generated assets, nginx proxy path, browser console and API CORS origin.
