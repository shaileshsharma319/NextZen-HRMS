# Stage 7 — Recruitment, candidates and onboarding

Stage 7 adds tenant-isolated manpower planning, job publishing, protected candidate records, configurable pipelines, interviews, assessments, versioned offers, pre-joining, onboarding, background verification and employee referrals.

## Security and retention

Candidate contact details and pre-joining payloads use ASP.NET Core Data Protection. Candidate documents use validated private storage and audit every upload and download. Compensation, offer compensation, candidate documents and background verification use separate permissions. Rejected-candidate retention is represented by `RetainUntilUtc` and `RetentionStatus`; production deployments should run an approved retention/anonymisation job after legal review.

Managers receive scoped recruitment permissions but API queries restrict requisitions and jobs to records where they are the hiring manager unless `recruitment.manage` is granted. Recruiters and HR administrators receive broader access through explicit permissions.

## Workflow

Requisitions use the reusable approval engine and progress from draft/submission through approval, rejection, closure or cancellation. Jobs can be internal or external and are visible on the anonymous careers endpoint only when open and published.

Candidate applications use effective tenant/company pipeline stages. Every movement writes immutable stage history. Rejection and on-hold stages require reasons; stages may require transition comments.

Offers retain every compensation version and require approval before release. Candidate-to-employee conversion uses a serializable transaction, the configured employee-number sequence, duplicate email checks and an idempotent candidate-to-employee link.

## Provider abstractions

- `IRecruitmentCalendarProvider` supports future Microsoft 365 and Google Calendar adapters.
- `IElectronicSignatureProvider` supports external e-signature providers.
- `IOfferDocumentGenerator` supports production PDF rendering.
- `IRecruitmentNotificationPublisher` separates recruitment events from SMTP or other delivery channels.

## Migration

```bash
dotnet ef database update --project src/NextZen.Infrastructure --startup-project src/NextZen.Api
```

The migration is `20260715170000_RecruitmentCandidateOnboarding`.
