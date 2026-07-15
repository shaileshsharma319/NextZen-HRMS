# Stage 6 — Payroll, salary, tax and settlement

Stage 6 adds tenant-isolated payroll calendars and periods, effective-dated salary components and templates, salary revisions, deterministic payroll runs, immutable component snapshots, configurable statutory rules, loans, reimbursements, variable pay, tax declarations and projections, bank-payment batches, payslips, and full-and-final settlement.

All monetary fields use PostgreSQL `numeric(18,2)` and .NET `decimal`. Published runs cannot be recalculated. Recalculation creates a new run version and leaves prior results unchanged. Bank account numbers and tax identifiers are protected using ASP.NET Core Data Protection and are excluded from audit payloads.

## Migration

```bash
dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
```

The Stage 6 migration is `20260715130000_PayrollSalaryTaxSettlement`. Before production deployment, back up PostgreSQL, test the migration against a restored copy, compare the EF model with the checked-in snapshot, and only then update the production database.

## Workflow

Payroll runs move through Open → Calculated → Validated → Approved → Locked → Published. A user with `payroll.reopen` may reopen a locked, unpublished run. Published payroll is never silently changed. Rollback is restricted to calculated or validated runs.

Statutory rules contain effective dates, optional bounds and rates, formulas, and provider-specific JSON. The repository intentionally contains no current PF, ESI, professional-tax, labour-welfare-fund, TDS, gratuity, bonus, or leave-encashment rates.

## Production notes

- Retain the existing JWT, PostgreSQL, Redis, Data Protection, SMTP, and seed environment variables documented in the root README.
- Persist Data Protection keys and payroll document volumes across deployments.
- Replace the basic PDF provider with an approved provider when encrypted/password-protected PDFs are required.
- Register additional `IBankPaymentExportProvider` implementations for each bank format.
- Grant compensation, tax, bank-payment, and settlement permissions explicitly. Managers receive none of those sensitive permissions by default.
