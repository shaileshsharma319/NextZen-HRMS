# Stage 9: Learning, Training, Skills and Certifications

## Delivery summary

Stage 9 adds a tenant-isolated learning domain, protected assessment and evidence data, hierarchy-scoped employee access, provider-neutral storage/calendar/notifications, REST APIs, Vue workspaces, a dedicated migration, model snapshot wiring, and unit/security test source. All persisted timestamps are UTC; session time-zone identifiers are retained for tenant/work-location display.

## Directory tree

```text
src/
  Modules/NextZen.Modules.Learning/
    CatalogModels.cs
    TrainingModels.cs
    EnrollmentProgressModels.cs
    AssessmentModels.cs
    CertificateSkillModels.cs
    PathRequestFeedbackModels.cs
  NextZen.Infrastructure/
    Learning/LearningServices.cs
    Persistence/Configurations/Stage9Configuration.cs
    Persistence/Migrations/20260716010000_LearningTrainingSkillsCertifications.cs
  NextZen.Api/Controllers/
    LearningController.cs
    LearningAdministrationController.cs
  NextZen.Web/src/views/
    LearningDashboardView.vue
    LearningCatalogueView.vue
    MyLearningView.vue
    LearningAdminView.vue
tests/NextZen.UnitTests/
  LearningTests.cs
  LearningSecurityTests.cs
```

## Entity and relationship design

- `LearningCourse -> CourseVersion -> CourseModule -> CourseLesson` makes publication/version boundaries explicit. Published versions are immutable and a new version is required for content change. Courses have prerequisites and organization targets.
- `TrainingProgramme -> TrainingBatch -> TrainingSession -> SessionAttendance` holds delivery schedules, registration windows, capacity, cost, location, trainer, venue, meeting link, UTC instants, and display time zone.
- `LearningAssignment -> CourseEnrollment -> CourseProgress/ModuleProgress/LessonProgress` separates assignment history from repeat enrolments and granular progress. Wait-list entries are batch ordered and promoted after cancellation.
- `QuestionBank -> AssessmentQuestion`, `LearningAssessment -> AssessmentAttempt -> AssessmentAnswer/AssessmentResultHistory` separates reusable questions, availability/retake policy, immutable attempt history, protected submissions, and manual grading.
- `CertificateTemplate -> LearningCertificate -> CertificateDownload` supports numbering, expiry, revocation, reissue lineage, public verification hashes, and download history.
- `LearningSkill -> SkillProficiencyLevel -> EmployeeLearningSkill` and `CertificationDefinition -> EmployeeCertificationRecord` cover self/manager/assessment sources, evidence, verification, expiry, reminders, and history.
- `LearningPath -> LearningPathCourse -> LearningPathEnrollment` holds ordered mandatory/optional steps, path prerequisites, version pinning, completion rules, targets, and optional certification.
- Training requests, request history, instructors, vendors, and protected/anonymous feedback are separate tenant aggregates.

## Course content and secure storage

`ILearningStorage` extends the storage contract used by local storage and can be replaced by MinIO, Azure Blob Storage, or S3 without changing controllers. Stored names are opaque, paths are canonicalized, type/signature and size are validated, hashes are recorded, and content is streamed only after enrolment/hierarchy/management authorization. Content access creates a metadata-only access record. Supported local formats are PDF, JPEG, PNG, DOCX, PPTX, and MP4; links remain external metadata.

## Enrolment and progress

Enrolment checks publication, course validity and prerequisite completions, employee scope, registration/capacity, and approval state. Full batches create ordered wait-list records. Cancellation writes history and promotes the first waiting learner. Progress is the decimal average of required lessons only, clamps invalid percentages, records position/time/start/last access/completion, and derives overdue/completed state.

## Assessment security

Correct answers and learner answers are protected using separate ASP.NET data-protection purpose strings. Learner assessment DTOs never select `CorrectAnswerProtected`. Attempts enforce availability, ownership, attempt limits, and UTC time limits. Objective answers are auto-scored with configured negative marks; essay, short-answer and practical questions require authorized manual evaluation. Results are returned only after submission. Audit payloads remain null so answers never enter audit content.

## Certificates

Numbers use `PREFIX-YEAR-SEQUENCE`. Verification uses a random code returned once at issue time, stores only its SHA-256 hash plus a lookup prefix, and exposes only certificate number, course title, dates, and status publicly. Employee identifiers and private documents are excluded. Revocation is immediate; reissue lineage is represented by `PreviousCertificateId`; download records are tenant-owned.

## APIs

- Catalogue/content: `GET/POST /api/learning/courses`, course detail, version, publish, archive, prerequisite, modules, lessons, secure lesson content.
- Programmes/sessions: programmes, batches, sessions, cancellation/reschedule/substitution, attendance.
- Enrolment/assignment/progress: assignments, enrolments, cancellation/re-enrolment, wait list promotion, lesson/course progress.
- Assessments: question banks/questions, assessment administration, learner projection, attempts/submissions, manual evaluation.
- Certificates: templates, issue, public verify, revoke; models support reissue/download history.
- Skills/certifications: catalogue, proficiency levels, declarations, manager validation, certification records and verification.
- Paths/requests: paths and ordered courses, training request submission and approval/rejection history.
- People/providers: instructors, vendors, attendance and feedback.
- Reports: `/api/learning/reports/summary` plus pageable/filterable resource endpoints.

All asynchronous API/database/storage operations accept cancellation tokens. List APIs use bounded pagination where the result can grow.

## Permissions

The complete requested `learning.*` permission set is registered in `SystemPermissions.All`. Catalogue/content/assessment/certificate/skill/certification/path/request/instructor/vendor/feedback/report actions use dedicated policies. Self endpoints resolve the authenticated user's employee. Team endpoints use the recursive reporting tree. Manage permissions or super-admin status provide broader scope.

## Audit and notifications

Every changed Stage 9 entity creates a metadata-only `Learning.{Entity}.{State}` audit event. This covers course/version/publication/archive, content metadata/access, sessions, enrolment/assignment/wait list, assessments/results, certificates, skills/certifications, paths, requests, instructors/vendors, and feedback without answers, documents, or evidence payloads.

Provider-independent notification events are emitted for assignment, session changes, assessment results, certificate issue, request decisions, and wait-list promotion. `ILearningNotificationPublisher` is the delivery seam for due/overdue, session approaching, availability, expiry, and approval reminder schedulers. `ILearningCalendarProvider` is the calendar/meeting seam.

## Vue screens

Permission-aware routes cover learning dashboard, catalogue/detail, administration, content builder, calendar/session administration, my/team learning, assignments, assessments/evaluation, certificates, skills/team matrix, certifications, paths, requests, instructors, vendors, feedback, and reports. Related screens share focused Vue workspaces rather than duplicating data-loading logic.

## Tests

Added source tests for decimal progress/completion, passing calculations, attempt/time limits, correct-answer projection, protected answers/evidence/certifications, tenant ownership, concurrency, and public certificate privacy. The implementation also contains explicit guards for publication, prerequisites/cycles, mandatory assignment targets, wait-list promotion, manual-evaluation permission, numbering/hash verification/revocation, skill hierarchy validation, certification expiry dates, training request rejection reason, manager hierarchy, tenant filters, content authorization, anonymity, and archived/unpublished courses.

## Static and runtime checks

Static inspection completed: project XML parsing; Stage 9 project/reference/solution wiring; entity-to-tenant-filter coverage; permission registration; route/screen enumeration; migration/table enumeration; no Stage 9 TODO or placeholder exception; snapshot configuration hook.

Runtime validation is pending. The current Windows environment has no .NET, Node, npm, Docker, or bundled workspace runtime, and Ubuntu commands were not executed. Compilation, migration application, tests, TypeScript build, and Docker startup are therefore **not passed**.

## Known limitations

- The local storage adapter intentionally supports a bounded file allow-list; object-store adapters and malware scanning are deployment integrations.
- Calendar/meeting and notification delivery implementations are provider-neutral logging/no-op adapters; production providers and recurring reminder workers remain deployment work.
- Assessment answer randomization metadata is implemented; stable per-attempt shuffle persistence should be added if a regulated exam requires reproducible order.
- Public verification is QR-ready because a QR can encode the verification URL/code; image rendering is left to the certificate document provider.
- Certificate PDF rendering is template/model ready but no production-grade PDF renderer is bundled.

## Exact Ubuntu validation commands

```bash
cd /path/to/NextZen-HRMS
dotnet --info
node --version
npm --version
docker --version

dotnet restore NextZen-HRMS.sln
dotnet build NextZen-HRMS.sln --configuration Release --no-restore

dotnet tool restore
dotnet ef migrations list --project src/NextZen.Infrastructure/NextZen.Infrastructure.csproj --startup-project src/NextZen.Api/NextZen.Api.csproj
dotnet ef database update --project src/NextZen.Infrastructure/NextZen.Infrastructure.csproj --startup-project src/NextZen.Api/NextZen.Api.csproj

dotnet test tests/NextZen.UnitTests/NextZen.UnitTests.csproj --configuration Release --no-build
dotnet test tests/NextZen.IntegrationTests/NextZen.IntegrationTests.csproj --configuration Release --no-build

npm --prefix src/NextZen.Web ci
npm --prefix src/NextZen.Web run test -- --run
npm --prefix src/NextZen.Web run build

docker compose config
docker compose build --no-cache
docker compose up -d
docker compose ps
curl --fail http://localhost/health/ready
docker compose logs --no-color --tail=200 api web postgres redis
```
