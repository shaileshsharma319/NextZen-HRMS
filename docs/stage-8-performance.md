# Stage 8 — Performance management

Stage 8 adds tenant-scoped performance cycles, effective cycle applicability and assignments, goal/KRA/KPI libraries, cascading goals, competency libraries and mappings, configurable rating scales, multi-reviewer assessments, calibration, continuous feedback, recognition, one-to-ones, performance improvement plans, development plans, and restricted succession readiness.

## Rules and workflow

- Cycle date windows and weights are configuration data. Rating scales are not seeded or hard-coded.
- Employee goal weights must equal the cycle's `RequiredGoalWeight` before submission.
- Overall scoring uses a configurable arithmetic formula with goal and competency variables. All scores use decimal arithmetic.
- Review content, private feedback, manager notes, PIP checkpoint notes, and succession notes use ASP.NET Core Data Protection.
- Finalized reviews and closed cycles are immutable. Reopening requires the dedicated permission and a reason. Locked calibration groups reject score changes.
- Manager access is evaluated through the employee reporting hierarchy. HR, PIP, calibration, private-feedback, and succession capabilities have separate permissions.
- Every performance table is tenant filtered, soft deleted, audited, and uses an optimistic concurrency token.
- Performance audit records contain entity/action metadata only; protected review contents, private notes, and succession notes are deliberately omitted.

## Provider boundaries

Performance reminders are published through `IPerformanceNotificationPublisher`; the default provider writes structured events. A production queue, email, or messaging provider can replace it without changing performance workflows. Development actions retain an external provider reference for a later learning-management integration.

## Migration and verification

Back up PostgreSQL and Data Protection keys before applying the migration.

    dotnet restore NextZen-HRMS.sln
    dotnet build NextZen-HRMS.sln --no-restore
    dotnet test NextZen-HRMS.sln --no-build
    dotnet ef migrations list --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
    dotnet ef migrations has-pending-model-changes --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
    dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
    npm --prefix src/NextZen.Web ci
    npm --prefix src/NextZen.Web run build
    npm --prefix src/NextZen.Web test -- --run
    docker compose config

## Production review

Configure rating scales, formulas, applicability, review stages, reminder delivery, and retention with HR before launching a cycle. Confirm manager hierarchy data and explicitly grant succession access only to authorized HR leadership. Preserve Data Protection keys for as long as protected performance records must remain readable.
