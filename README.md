# NextZen-HRMS

NextZen-HRMS is a tenant-aware modular-monolith HR platform built with ASP.NET Core 10, Vue 3, PostgreSQL 18, and Redis 8.

## Stage 3 capabilities

- Initial PostgreSQL migration and EF model snapshot
- ASP.NET Core Identity, JWT access tokens, hashed rotating refresh tokens, roles, and permissions
- Idempotent production bootstrap for the default organization and initial SuperAdmin
- persistent Data Protection keys, strict CORS, HSTS, HTTPS redirection, secure cookie policy, request limits, security headers, and authentication rate limits
- structured JSON console and daily rolling-file logs with correlation IDs
- PostgreSQL, Redis, application, readiness, and liveness health probes
- scheduled refresh-token, password-reset-request, and audit-log retention
- production Docker Compose and Nginx configuration

## Requirements

- .NET 10 SDK and dotnet-ef 10
- Node.js 24 and npm
- PostgreSQL 18 and Redis 8, or Docker Engine with Compose v2
- SMTP server for production password resets
- TLS termination at Nginx, a load balancer, or an ingress controller

## Configuration

All secrets must be supplied through environment variables or a production secret manager. appsettings.json contains no usable passwords or signing keys.

Required production values:

- ConnectionStrings__PostgreSQL
- ConnectionStrings__Redis
- Jwt__Key, with at least 64 characters of cryptographically random material
- Seed__SuperAdminEmail and Seed__SuperAdminPassword when Seed__Enabled is true
- WebSecurity__AllowedOrigins__0
- Smtp__Host, Smtp__FromAddress, and Smtp__ResetUrl

Docker equivalents are documented in .env.example. Never commit the populated .env file.

## Local development

Set configuration:

    export ConnectionStrings__PostgreSQL='Host=localhost;Port=5432;Database=nextzen_hrms;Username=nextzen;Password=YOUR_PASSWORD'
    export NEXTZEN_CONNECTION_STRING="$ConnectionStrings__PostgreSQL"
    export ConnectionStrings__Redis='localhost:6379,password=YOUR_REDIS_PASSWORD'
    export Jwt__Key="$(openssl rand -base64 64)"

Restore, build, and test:

    dotnet restore NextZen-HRMS.sln
    dotnet build NextZen-HRMS.sln --configuration Debug --no-restore
    dotnet test NextZen-HRMS.sln --configuration Debug --no-build

Start the API after applying the database migration:

    dotnet run --project src/NextZen.Api

Start the frontend in a second terminal:

    cd src/NextZen.Web
    npm install
    npm run dev

## Database migration

The initial migration is committed as 20260714180000_InitialEnterpriseSchema. Review migrations before applying them.

Install the tool:

    dotnet tool install --global dotnet-ef --version 10.0.0

List migrations:

    dotnet ef migrations list --project src/NextZen.Infrastructure --startup-project src/NextZen.Api

Apply migrations:

    dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api

Generate an idempotent production script:

    dotnet ef migrations script --idempotent --project src/NextZen.Infrastructure --startup-project src/NextZen.Api --output artifacts/nextzen-migration.sql

For later schema changes:

    dotnet ef migrations add DescriptiveMigrationName --project src/NextZen.Infrastructure --startup-project src/NextZen.Api --output-dir Persistence/Migrations

## Production bootstrap

When Seed__Enabled is true, startup idempotently creates:

- the configured default tenant, company, branch, department, and designation
- SuperAdmin, CompanyAdmin, HRAdmin, Manager, and Employee roles
- default permissions and role-permission mappings
- one initial SuperAdmin using environment-supplied credentials

Existing administrator passwords are never overwritten. Disable seeding after successful provisioning if your deployment policy requires one-time bootstrap.

## Docker deployment

Create the environment file:

    cp .env.example .env

Populate every blank secret. Validate and start:

    docker compose config
    docker compose build --pull
    docker compose up -d
    docker compose ps
    docker compose logs -f api

PostgreSQL and Redis bind only to loopback. The public application is exposed through the Nginx frontend on WEB_PORT. Persistent volumes retain PostgreSQL data, Redis data, API logs, and Data Protection keys.

For internet deployment, terminate TLS before the web container or replace the Nginx configuration with a certificate-enabled server block. Preserve X-Forwarded-Proto so ASP.NET Core can enforce HTTPS and HSTS correctly.

## Health endpoints

- GET /health — combined status
- GET /health/application — API process
- GET /health/postgres — PostgreSQL
- GET /health/redis — Redis
- GET /health/ready — dependencies required to serve traffic
- GET /health/live — process liveness

## Logging

Serilog writes compact JSON to standard output and daily files under logs/. Thirty rolling files are retained by default. Every response carries X-Correlation-ID; the same value is included in request logs. Mount or ship the log volume to your centralized logging platform.

## Backup

Create a PostgreSQL custom-format backup:

    mkdir -p backups
    docker compose exec -T postgres pg_dump -U nextzen -d nextzen_hrms --format=custom > backups/nextzen-$(date +%Y%m%d-%H%M%S).dump

Back up the Data Protection key volume whenever application data is backed up. Losing these keys invalidates protected tokens and any future protected payloads.

Test backups regularly on an isolated environment.

## Restore

Restoring replaces database state. Stop API traffic and verify the target database before proceeding:

    docker compose stop api web
    docker compose exec -T postgres dropdb -U nextzen --if-exists nextzen_hrms
    docker compose exec -T postgres createdb -U nextzen nextzen_hrms
    docker compose exec -T postgres pg_restore -U nextzen -d nextzen_hrms --clean --if-exists < backups/YOUR_BACKUP.dump
    docker compose start api web

Restore the matching Data Protection key backup when restoring protected application data.

## Upgrade process

1. Read release and migration notes.
2. Back up PostgreSQL and Data Protection keys.
3. Generate and review an idempotent migration script.
4. Test the application and migration against a restored staging backup.
5. Put the application in maintenance mode if the migration is not backward-compatible.
6. Pull or build the new images.
7. Apply the migration.
8. Start the new containers and verify /health/ready.
9. Monitor structured logs and retain the previous image for rollback.

Commands:

    docker compose build --pull
    docker compose up -d
    docker compose ps
    docker compose logs --since=10m api

## Security and retention

Authentication endpoints are rate-limited. Request bodies default to 1 MB. Refresh tokens are stored only as SHA-512 hashes, rotate on use, and are family-revoked on reuse. Password-reset requests store only token hashes and are single-use. Cleanup retention is controlled by Cleanup configuration.

## Stage 4 employee and organization administration

Stage 4 adds tenant-scoped administration for companies, branches, departments, designations, employment types, grades, cost centres, work locations, and holiday calendars. Employee APIs provide filtered pagination, create/update, soft-delete/restore, transfer, promotion, manager assignment, lifecycle status, exit processing, history, profile sections, masked and protected bank details, and secure document storage.

Employee numbers are generated transactionally from `employee_number_sequences`. Production seed creates a branch-specific `NZ/{BRANCH}/{YEAR}/{SEQUENCE}` configuration. Change the prefixes, numeric length, starting value, and calendar/financial year mode in that table before creating employees if your numbering policy differs.

Apply the dedicated Stage 4 migration after reviewing it:

    dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api

Document storage defaults to `storage/documents` with a 10 MB per-file limit. Docker persists it in the `employee_documents` volume. Configure `Documents__RootPath` and `Documents__MaximumBytes` (or the matching Docker environment values) for each deployment. Only PDF, JPEG, PNG, and DOCX content with matching signatures is accepted. Back up the document volume with PostgreSQL and Data Protection keys.

Stage 4 verification commands:

    dotnet restore NextZen-HRMS.sln
    dotnet build NextZen-HRMS.sln --no-restore
    dotnet test NextZen-HRMS.sln --no-build
    npm --prefix src/NextZen.Web install
    npm --prefix src/NextZen.Web run build
    npm --prefix src/NextZen.Web test
    docker compose config

## Stage 5 attendance, shifts, leave, and approvals

Stage 5 adds effective-dated shifts and weekly-off patterns, rotational assignments, UTC punch storage, time-zone-aware daily calculation, attendance imports, corrections, regularization, monthly processing and locking, configurable leave policies and balances, and a reusable multi-step approval workflow.

User accounts used for employee self-service must be linked to an employee with:

    POST /api/employees/{employeeId}/link-user/{userId}

Attendance import files use the columns `employee,timestamp,direction,device`. CSV and XLSX are supported. Timestamps must include an offset or UTC designator. Biometric integrations implement `IBiometricPunchProvider`; vendor adapters can be registered without changing attendance processing.

Leave types and policies are intentionally not statutory defaults. Administrators configure effective dates, accrual, carry-forward, encashment, balance limits, duration limits, sandwich treatment, prefix/suffix handling, half days, negative balances, and supporting-document thresholds. Production seed creates only generic manager approval definitions for leave, attendance regularization, and overtime; review or replace these before production use.

Apply the Stage 5 migration:

    dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api

Useful validation commands:

    dotnet restore NextZen-HRMS.sln
    dotnet build NextZen-HRMS.sln --no-restore
    dotnet test NextZen-HRMS.sln --no-build
    npm --prefix src/NextZen.Web install
    npm --prefix src/NextZen.Web run build
    npm --prefix src/NextZen.Web test
    docker compose config

## Stage 6 payroll and settlement

Stage 6 implements configurable payroll calendars, components and statutory rules; effective-dated salary structures and revisions; versioned calculation, validation, approval, locking and publication; loans, reimbursements and variable pay; tax declarations and projections; payslips; pluggable bank exports; and full-and-final settlement.

See [docs/stage-6-payroll.md](docs/stage-6-payroll.md) for workflow, migration, security boundaries and production notes. No statutory rates, tax slabs, passwords, bank formats, tenant IDs or secrets are embedded in source code.

Apply the Stage 6 migration after backing up and validating against a restored database:

    dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api

## Stage 7 recruitment and onboarding

Stage 7 implements manpower requisitions, job openings and public careers, protected candidate profiles and documents, configurable recruitment pipelines, interviews, assessments, versioned offers, pre-joining, onboarding, background verification, referrals, recruitment notifications and transactional candidate conversion.

See [docs/stage-7-recruitment.md](docs/stage-7-recruitment.md) for security, retention, provider abstractions and deployment notes.

## Stage 8 performance management

Stage 8 implements configurable cycles, goals and cascading KRAs/KPIs, competency mapping, self/manager/additional/360 reviews, decimal scoring, configurable ratings, calibration, continuous feedback, one-to-ones, PIPs, development plans, and restricted succession readiness.

No rating scale or score formula is hard-coded. Private review content and confidential notes are protected and excluded from audit payloads. See [docs/stage-8-performance.md](docs/stage-8-performance.md) for workflow, security boundaries, migration, and verification commands.

## License

Community source is distributed under AGPL-3.0. Commercial licensing may be offered separately.
