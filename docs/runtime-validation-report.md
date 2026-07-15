# Version 1.0 runtime validation report

## Decision

`NOT APPROVED FOR PRODUCTION`

The current host is Windows and does not provide an Ubuntu distribution, .NET SDK, Node/npm, Docker, PostgreSQL client, Redis client or jq. The exposed `.git` directory is not recognized as a repository. Therefore no critical runtime, migration, database, deployment, smoke, security, performance or restore gate can be marked passed.

## Evidence and corrections

- Verified `.github/workflows/ci.yml` exists at the correct repository-relative path.
- Found and corrected malformed API and web Dockerfile continuations, root nginx runtime, web port mismatch, Redis health-check quoting and host database/Redis port publication.
- Updated CI to Node 24, warnings-as-errors, tests with coverage, EF pending-model validation, .NET/npm vulnerability checks, Docker build and artifact publication.
- Added the .NET EF 10 tool manifest and release validation script.
- Added CSV formula neutralization before quoting.
- No `.env`, dumps, private keys, build output or uploaded-document files were found by filesystem pattern scan. Git tracked-file verification remains blocked because repository metadata is unavailable.
- `package-lock.json` is absent. Node 24 must generate and commit it before `npm ci`, frontend CI or Docker builds can pass.

## Unexecuted critical gates

Restore/build/tests; EF drift and all eight migrations; clean/upgrade PostgreSQL and seed idempotency; frontend install/build/tests; Docker deployment; workflow execution; smoke/security/dependency/image/performance tests; backup restoration; production verification.

Run `scripts/validate-release.sh` on a clean Ubuntu 24.04 validation host after generating the npm lockfile. Attach its artifacts plus database, smoke, security, load and disaster-recovery evidence before reconsidering the decision.

## Required final evidence fields

| Area | Current result |
|---|---|
| Runtime versions | Git and Windows OpenSSL only; required Ubuntu toolchain unavailable |
| Compilation errors/fixes | Dockerfile syntax issues fixed; .NET compilation not executed |
| Release build | Not executed |
| Unit/integration tests and coverage | Not executed; no totals or coverage claimed |
| Frontend build/tests | Not executed; blocked by absent lockfile and Node 24 |
| EF drift/migrations/table count | Not executed; final table count unverified |
| API/routes/permissions | Source inventory only; runtime OpenAPI count unverified |
| Docker services | Not started; health and persistence unverified |
| Smoke workflows | 0/22 executed |
| Security | Static corrections only; tenant/BOLA/JWT/upload/XSS/injection tests unexecuted |
| Vulnerabilities | Scanners added to CI; scans unexecuted |
| Performance | No load results; CPU/memory/latency unverified |
| Backup/restore | No successful restore; RPO/RTO unverified |
| CI | Workflow hardened but not executed |
| Remaining critical issue | Generate/commit Node 24 package lock, restore valid Git metadata, execute all gates |

## Release notes status

The existing Version 1.0 release notes remain release-candidate notes. They must not be retagged as `1.0.0` until the release gate is fully checked, immutable test/scan artifacts are retained, and a successful backup restore and production deployment verification are signed off.
