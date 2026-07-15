using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NextZen.Modules.Audit;
using NextZen.Modules.Employees;
using NextZen.Modules.Identity;
using NextZen.Modules.Organization;
using NextZen.Modules.Attendance;
using NextZen.Modules.Payroll;
using NextZen.Modules.Recruitment;
using NextZen.Modules.Performance;
using NextZen.Modules.Learning;
using NextZen.Modules.Enterprise;
using NextZen.Shared;
using NextZen.Infrastructure.Persistence.Configurations;

namespace NextZen.Infrastructure.Persistence;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ICurrentUserContext currentUser)
    : IdentityDbContext<ApplicationUser, ApplicationRole, Guid,
        IdentityUserClaim<Guid>, ApplicationUserRole, IdentityUserLogin<Guid>,
        IdentityRoleClaim<Guid>, IdentityUserToken<Guid>>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetRequest> PasswordResetRequests => Set<PasswordResetRequest>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmploymentType> EmploymentTypes => Set<EmploymentType>();
    public DbSet<EmployeeGrade> EmployeeGrades => Set<EmployeeGrade>();
    public DbSet<CostCentre> CostCentres => Set<CostCentre>();
    public DbSet<WorkLocation> WorkLocations => Set<WorkLocation>();
    public DbSet<HolidayCalendar> HolidayCalendars => Set<HolidayCalendar>();
    public DbSet<Holiday> Holidays => Set<Holiday>();
    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
    public DbSet<EmployeeBankDetail> EmployeeBankDetails => Set<EmployeeBankDetail>();
    public DbSet<EmployeeEducation> EmployeeEducations => Set<EmployeeEducation>();
    public DbSet<PreviousEmployment> PreviousEmployments => Set<PreviousEmployment>();
    public DbSet<EmployeeSkill> EmployeeSkills => Set<EmployeeSkill>();
    public DbSet<EmployeeCertification> EmployeeCertifications => Set<EmployeeCertification>();
    public DbSet<EmployeeDependant> EmployeeDependants => Set<EmployeeDependant>();
    public DbSet<EmployeeIdentityDocument> EmployeeIdentityDocuments => Set<EmployeeIdentityDocument>();
    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();
    public DbSet<EmployeeHistory> EmployeeHistories => Set<EmployeeHistory>();
    public DbSet<EmployeeNumberSequence> EmployeeNumberSequences => Set<EmployeeNumberSequence>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<ShiftDefinition> Shifts => Set<ShiftDefinition>();
    public DbSet<ShiftWeeklyOff> ShiftWeeklyOffs => Set<ShiftWeeklyOff>();
    public DbSet<ShiftAssignment> ShiftAssignments => Set<ShiftAssignment>();
    public DbSet<AttendancePunch> AttendancePunches => Set<AttendancePunch>();
    public DbSet<DailyAttendance> DailyAttendances => Set<DailyAttendance>();
    public DbSet<AttendanceRegularization> AttendanceRegularizations => Set<AttendanceRegularization>();
    public DbSet<AttendancePeriodLock> AttendancePeriodLocks => Set<AttendancePeriodLock>();
    public DbSet<OvertimeRequest> OvertimeRequests => Set<OvertimeRequest>();
    public DbSet<AttendanceImportBatch> AttendanceImportBatches => Set<AttendanceImportBatch>();
    public DbSet<AttendanceImportError> AttendanceImportErrors => Set<AttendanceImportError>();
    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeavePolicy> LeavePolicies => Set<LeavePolicy>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveBalanceLedger> LeaveBalanceLedger => Set<LeaveBalanceLedger>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<ApprovalDefinition> ApprovalDefinitions => Set<ApprovalDefinition>();
    public DbSet<ApprovalDefinitionStep> ApprovalDefinitionSteps => Set<ApprovalDefinitionStep>();
    public DbSet<ApprovalInstance> ApprovalInstances => Set<ApprovalInstance>();
    public DbSet<ApprovalAction> ApprovalActions => Set<ApprovalAction>();
    public DbSet<PayrollCalendar> PayrollCalendars=>Set<PayrollCalendar>();public DbSet<PayrollPeriod> PayrollPeriods=>Set<PayrollPeriod>();public DbSet<PayGroup> PayGroups=>Set<PayGroup>();public DbSet<SalaryComponent> SalaryComponents=>Set<SalaryComponent>();public DbSet<StatutoryRule> StatutoryRules=>Set<StatutoryRule>();
    public DbSet<SalaryTemplate> SalaryTemplates=>Set<SalaryTemplate>();public DbSet<SalaryTemplateComponent> SalaryTemplateComponents=>Set<SalaryTemplateComponent>();public DbSet<EmployeeSalaryStructure> EmployeeSalaryStructures=>Set<EmployeeSalaryStructure>();public DbSet<EmployeeSalaryComponent> EmployeeSalaryComponents=>Set<EmployeeSalaryComponent>();public DbSet<SalaryRevision> SalaryRevisions=>Set<SalaryRevision>();public DbSet<SalaryImportBatch> SalaryImportBatches=>Set<SalaryImportBatch>();
    public DbSet<PayrollRun> PayrollRuns=>Set<PayrollRun>();public DbSet<PayrollInput> PayrollInputs=>Set<PayrollInput>();public DbSet<EmployeePayrollResult> EmployeePayrollResults=>Set<EmployeePayrollResult>();public DbSet<PayrollComponentSnapshot> PayrollComponentSnapshots=>Set<PayrollComponentSnapshot>();public DbSet<PayslipDocument> PayslipDocuments=>Set<PayslipDocument>();
    public DbSet<LoanType> LoanTypes=>Set<LoanType>();public DbSet<EmployeeLoan> EmployeeLoans=>Set<EmployeeLoan>();public DbSet<LoanInstallment> LoanInstallments=>Set<LoanInstallment>();public DbSet<LoanLedger> LoanLedger=>Set<LoanLedger>();public DbSet<ReimbursementType> ReimbursementTypes=>Set<ReimbursementType>();public DbSet<ReimbursementClaim> ReimbursementClaims=>Set<ReimbursementClaim>();public DbSet<VariablePay> VariablePay=>Set<VariablePay>();public DbSet<TaxDeclaration> TaxDeclarations=>Set<TaxDeclaration>();public DbSet<TaxProjection> TaxProjections=>Set<TaxProjection>();
    public DbSet<BankPaymentBatch> BankPaymentBatches=>Set<BankPaymentBatch>();public DbSet<BankPaymentItem> BankPaymentItems=>Set<BankPaymentItem>();public DbSet<FullAndFinalSettlement> FullAndFinalSettlements=>Set<FullAndFinalSettlement>();
    public DbSet<ManpowerRequisition> ManpowerRequisitions=>Set<ManpowerRequisition>();public DbSet<RecruitmentPipelineStage> RecruitmentPipelineStages=>Set<RecruitmentPipelineStage>();public DbSet<JobOpening> JobOpenings=>Set<JobOpening>();public DbSet<JobOpeningHistory> JobOpeningHistories=>Set<JobOpeningHistory>();
    public DbSet<Candidate> Candidates=>Set<Candidate>();public DbSet<CandidateSkill> CandidateSkills=>Set<CandidateSkill>();public DbSet<CandidateEducation> CandidateEducations=>Set<CandidateEducation>();public DbSet<CandidateExperience> CandidateExperiences=>Set<CandidateExperience>();public DbSet<CandidateCertification> CandidateCertifications=>Set<CandidateCertification>();public DbSet<CandidateDocument> CandidateDocuments=>Set<CandidateDocument>();public DbSet<CandidateNote> CandidateNotes=>Set<CandidateNote>();public DbSet<CandidateActivity> CandidateActivities=>Set<CandidateActivity>();public DbSet<JobApplication> JobApplications=>Set<JobApplication>();public DbSet<CandidateStageHistory> CandidateStageHistories=>Set<CandidateStageHistory>();
    public DbSet<InterviewRound> InterviewRounds=>Set<InterviewRound>();public DbSet<Interview> Interviews=>Set<Interview>();public DbSet<InterviewFeedback> InterviewFeedback=>Set<InterviewFeedback>();public DbSet<AssessmentDefinition> AssessmentDefinitions=>Set<AssessmentDefinition>();public DbSet<CandidateAssessment> CandidateAssessments=>Set<CandidateAssessment>();
    public DbSet<OfferTemplate> OfferTemplates=>Set<OfferTemplate>();public DbSet<CandidateOffer> CandidateOffers=>Set<CandidateOffer>();public DbSet<OfferVersion> OfferVersions=>Set<OfferVersion>();public DbSet<PreJoiningProfile> PreJoiningProfiles=>Set<PreJoiningProfile>();public DbSet<OnboardingChecklist> OnboardingChecklists=>Set<OnboardingChecklist>();public DbSet<OnboardingTask> OnboardingTasks=>Set<OnboardingTask>();public DbSet<BackgroundVerification> BackgroundVerifications=>Set<BackgroundVerification>();public DbSet<EmployeeReferral> EmployeeReferrals=>Set<EmployeeReferral>();
    public DbSet<PerformanceCycle> PerformanceCycles=>Set<PerformanceCycle>(); public DbSet<CycleApplicability> CycleApplicabilities=>Set<CycleApplicability>(); public DbSet<CycleEmployeeAssignment> CycleEmployeeAssignments=>Set<CycleEmployeeAssignment>(); public DbSet<GoalLibraryItem> GoalLibrary=>Set<GoalLibraryItem>(); public DbSet<PerformanceGoal> PerformanceGoals=>Set<PerformanceGoal>(); public DbSet<GoalMilestone> GoalMilestones=>Set<GoalMilestone>(); public DbSet<GoalHistory> GoalHistory=>Set<GoalHistory>(); public DbSet<GoalComment> GoalComments=>Set<GoalComment>(); public DbSet<GoalAttachment> GoalAttachments=>Set<GoalAttachment>();
    public DbSet<Competency> Competencies=>Set<Competency>(); public DbSet<CompetencyLevel> CompetencyLevels=>Set<CompetencyLevel>(); public DbSet<DesignationCompetency> DesignationCompetencies=>Set<DesignationCompetency>(); public DbSet<EmployeeCompetencyAssignment> EmployeeCompetencies=>Set<EmployeeCompetencyAssignment>(); public DbSet<PerformanceReview> PerformanceReviews=>Set<PerformanceReview>(); public DbSet<ReviewerAssignment> ReviewerAssignments=>Set<ReviewerAssignment>(); public DbSet<ReviewSection> ReviewSections=>Set<ReviewSection>(); public DbSet<ReviewHistory> ReviewHistory=>Set<ReviewHistory>();
    public DbSet<RatingScale> RatingScales=>Set<RatingScale>(); public DbSet<RatingLevel> RatingLevels=>Set<RatingLevel>(); public DbSet<RatingDistributionRule> RatingDistributionRules=>Set<RatingDistributionRule>(); public DbSet<CalibrationGroup> CalibrationGroups=>Set<CalibrationGroup>(); public DbSet<CalibrationEntry> CalibrationEntries=>Set<CalibrationEntry>(); public DbSet<CalibrationHistory> CalibrationHistory=>Set<CalibrationHistory>(); public DbSet<ContinuousFeedback> ContinuousFeedback=>Set<ContinuousFeedback>(); public DbSet<FeedbackRequest> FeedbackRequests=>Set<FeedbackRequest>(); public DbSet<OneToOneMeeting> OneToOneMeetings=>Set<OneToOneMeeting>(); public DbSet<OneToOneActionItem> OneToOneActionItems=>Set<OneToOneActionItem>();
    public DbSet<PerformanceImprovementPlan> PerformanceImprovementPlans=>Set<PerformanceImprovementPlan>(); public DbSet<PipCheckpoint> PipCheckpoints=>Set<PipCheckpoint>(); public DbSet<DevelopmentPlan> DevelopmentPlans=>Set<DevelopmentPlan>(); public DbSet<DevelopmentAction> DevelopmentActions=>Set<DevelopmentAction>(); public DbSet<CriticalPosition> CriticalPositions=>Set<CriticalPosition>(); public DbSet<SuccessionCandidate> SuccessionCandidates=>Set<SuccessionCandidate>();
    public DbSet<LearningCourse> LearningCourses=>Set<LearningCourse>(); public DbSet<CourseVersion> CourseVersions=>Set<CourseVersion>(); public DbSet<CoursePrerequisite> CoursePrerequisites=>Set<CoursePrerequisite>(); public DbSet<CourseTarget> CourseTargets=>Set<CourseTarget>(); public DbSet<CourseModule> CourseModules=>Set<CourseModule>(); public DbSet<CourseLesson> CourseLessons=>Set<CourseLesson>();
    public DbSet<TrainingProgramme> TrainingProgrammes=>Set<TrainingProgramme>(); public DbSet<TrainingBatch> TrainingBatches=>Set<TrainingBatch>(); public DbSet<TrainingSession> TrainingSessions=>Set<TrainingSession>(); public DbSet<SessionAttendance> SessionAttendances=>Set<SessionAttendance>(); public DbSet<LearningInstructor> LearningInstructors=>Set<LearningInstructor>(); public DbSet<TrainingVendor> TrainingVendors=>Set<TrainingVendor>();
    public DbSet<LearningAssignment> LearningAssignments=>Set<LearningAssignment>(); public DbSet<CourseEnrollment> CourseEnrollments=>Set<CourseEnrollment>(); public DbSet<TrainingWaitlistEntry> TrainingWaitlist=>Set<TrainingWaitlistEntry>(); public DbSet<CourseProgress> CourseProgress=>Set<CourseProgress>(); public DbSet<ModuleProgress> ModuleProgress=>Set<ModuleProgress>(); public DbSet<LessonProgress> LessonProgress=>Set<LessonProgress>(); public DbSet<LearningContentAccess> LearningContentAccess=>Set<LearningContentAccess>(); public DbSet<EnrollmentHistory> EnrollmentHistory=>Set<EnrollmentHistory>();
    public DbSet<QuestionBank> QuestionBanks=>Set<QuestionBank>(); public DbSet<AssessmentQuestion> AssessmentQuestions=>Set<AssessmentQuestion>(); public DbSet<LearningAssessment> LearningAssessments=>Set<LearningAssessment>(); public DbSet<AssessmentAttempt> AssessmentAttempts=>Set<AssessmentAttempt>(); public DbSet<AssessmentAnswer> AssessmentAnswers=>Set<AssessmentAnswer>(); public DbSet<AssessmentResultHistory> AssessmentResultHistory=>Set<AssessmentResultHistory>();
    public DbSet<CertificateTemplate> CertificateTemplates=>Set<CertificateTemplate>(); public DbSet<LearningCertificate> LearningCertificates=>Set<LearningCertificate>(); public DbSet<CertificateDownload> CertificateDownloads=>Set<CertificateDownload>(); public DbSet<LearningSkill> LearningSkills=>Set<LearningSkill>(); public DbSet<SkillProficiencyLevel> SkillProficiencyLevels=>Set<SkillProficiencyLevel>(); public DbSet<EmployeeLearningSkill> EmployeeLearningSkills=>Set<EmployeeLearningSkill>(); public DbSet<CertificationDefinition> CertificationDefinitions=>Set<CertificationDefinition>(); public DbSet<EmployeeCertificationRecord> EmployeeCertificationRecords=>Set<EmployeeCertificationRecord>(); public DbSet<SkillCertificationHistory> SkillCertificationHistory=>Set<SkillCertificationHistory>();
    public DbSet<LearningPath> LearningPaths=>Set<LearningPath>(); public DbSet<LearningPathCourse> LearningPathCourses=>Set<LearningPathCourse>(); public DbSet<LearningPathEnrollment> LearningPathEnrollments=>Set<LearningPathEnrollment>(); public DbSet<TrainingRequest> TrainingRequests=>Set<TrainingRequest>(); public DbSet<TrainingRequestHistory> TrainingRequestHistory=>Set<TrainingRequestHistory>(); public DbSet<LearningFeedback> LearningFeedback=>Set<LearningFeedback>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("nextzen");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("user_claims");
        builder.Entity<IdentityUserLogin<Guid>>().ToTable("user_logins");
        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("role_claims");
        builder.Entity<IdentityUserToken<Guid>>().ToTable("user_tokens");
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        Stage6Configuration.Configure(builder);
        Stage7Configuration.Configure(builder);
        Stage8Configuration.Configure(builder);
        Stage9Configuration.Configure(builder);
        Stage10Configuration.Configure(builder,currentUser);

        builder.Entity<ApplicationUser>().HasQueryFilter(user =>
            !user.IsDeleted &&
            (currentUser.IsSuperAdmin ||
             (currentUser.TenantId.HasValue && user.TenantId == currentUser.TenantId.Value)));
        builder.Entity<RefreshToken>().HasQueryFilter(token =>
            currentUser.IsSuperAdmin ||
             (currentUser.TenantId.HasValue && token.TenantId == currentUser.TenantId.Value));
        builder.Entity<PasswordResetRequest>().HasQueryFilter(request =>
            currentUser.IsSuperAdmin ||
            (currentUser.TenantId.HasValue && request.TenantId == currentUser.TenantId.Value));
        builder.Entity<ApplicationUserRole>().HasQueryFilter(link =>
            currentUser.IsSuperAdmin ||
            (currentUser.TenantId.HasValue && link.TenantId == currentUser.TenantId.Value));
        builder.Entity<Tenant>().HasQueryFilter(tenant =>
            !tenant.IsDeleted &&
            (currentUser.IsSuperAdmin ||
             (currentUser.TenantId.HasValue && tenant.Id == currentUser.TenantId.Value)));
        builder.Entity<Company>().HasQueryFilter(company =>
            !company.IsDeleted &&
            (currentUser.IsSuperAdmin ||
             (currentUser.TenantId.HasValue && company.TenantId == currentUser.TenantId.Value)));
        builder.Entity<Branch>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<Department>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<Designation>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<Employee>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<OrganizationMaster>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<Holiday>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<EmployeeSection>().HasQueryFilter(entity => !entity.IsDeleted &&
            (currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value)));
        builder.Entity<EmployeeNumberSequence>().HasQueryFilter(entity =>
            currentUser.IsSuperAdmin || (currentUser.TenantId.HasValue && entity.TenantId == currentUser.TenantId.Value));
        builder.Entity<AuditLog>().HasQueryFilter(log =>
            currentUser.IsSuperAdmin ||
            (currentUser.TenantId.HasValue && log.TenantId == currentUser.TenantId.Value));
        ApplyTenantFilter<ShiftDefinition>(builder,currentUser); ApplyTenantFilter<ShiftWeeklyOff>(builder,currentUser); ApplyTenantFilter<ShiftAssignment>(builder,currentUser);
        ApplyTenantFilter<AttendancePunch>(builder,currentUser); ApplyTenantFilter<DailyAttendance>(builder,currentUser); ApplyTenantFilter<AttendanceRegularization>(builder,currentUser); ApplyTenantFilter<AttendancePeriodLock>(builder,currentUser); ApplyTenantFilter<OvertimeRequest>(builder,currentUser); ApplyTenantFilter<AttendanceImportBatch>(builder,currentUser); ApplyTenantFilter<AttendanceImportError>(builder,currentUser);
        ApplyTenantFilter<LeaveType>(builder,currentUser); ApplyTenantFilter<LeavePolicy>(builder,currentUser); ApplyTenantFilter<LeaveBalance>(builder,currentUser); ApplyTenantFilter<LeaveBalanceLedger>(builder,currentUser); ApplyTenantFilter<LeaveRequest>(builder,currentUser);
        ApplyTenantFilter<ApprovalDefinition>(builder,currentUser); ApplyTenantFilter<ApprovalDefinitionStep>(builder,currentUser); ApplyTenantFilter<ApprovalInstance>(builder,currentUser); ApplyTenantFilter<ApprovalAction>(builder,currentUser);
        ApplyPayrollFilters(builder,currentUser);
        ApplyRecruitmentFilters(builder,currentUser);
        ApplyPerformanceFilters(builder,currentUser);
        ApplyLearningFilters(builder,currentUser);
        ApplyTenantFilter<ModuleProgress>(builder,currentUser);
        ApplyTenantFilter<LearningContentAccess>(builder,currentUser);
    }

    private static void ApplyTenantFilter<T>(ModelBuilder builder,ICurrentUserContext user) where T:AuditableEntity,ITenantEntity => builder.Entity<T>().HasQueryFilter(x=>!x.IsDeleted&&(user.IsSuperAdmin||(user.TenantId.HasValue&&x.TenantId==user.TenantId.Value)));
    private static void ApplyPayrollFilters(ModelBuilder b,ICurrentUserContext u){ApplyTenantFilter<PayrollCalendar>(b,u);ApplyTenantFilter<PayrollPeriod>(b,u);ApplyTenantFilter<PayGroup>(b,u);ApplyTenantFilter<SalaryComponent>(b,u);ApplyTenantFilter<StatutoryRule>(b,u);ApplyTenantFilter<SalaryTemplate>(b,u);ApplyTenantFilter<SalaryTemplateComponent>(b,u);ApplyTenantFilter<EmployeeSalaryStructure>(b,u);ApplyTenantFilter<EmployeeSalaryComponent>(b,u);ApplyTenantFilter<SalaryRevision>(b,u);ApplyTenantFilter<SalaryImportBatch>(b,u);ApplyTenantFilter<PayrollRun>(b,u);ApplyTenantFilter<PayrollInput>(b,u);ApplyTenantFilter<EmployeePayrollResult>(b,u);ApplyTenantFilter<PayrollComponentSnapshot>(b,u);ApplyTenantFilter<PayslipDocument>(b,u);ApplyTenantFilter<LoanType>(b,u);ApplyTenantFilter<EmployeeLoan>(b,u);ApplyTenantFilter<LoanInstallment>(b,u);ApplyTenantFilter<LoanLedger>(b,u);ApplyTenantFilter<ReimbursementType>(b,u);ApplyTenantFilter<ReimbursementClaim>(b,u);ApplyTenantFilter<VariablePay>(b,u);ApplyTenantFilter<TaxDeclaration>(b,u);ApplyTenantFilter<TaxProjection>(b,u);ApplyTenantFilter<BankPaymentBatch>(b,u);ApplyTenantFilter<BankPaymentItem>(b,u);ApplyTenantFilter<FullAndFinalSettlement>(b,u);}
    private static void ApplyRecruitmentFilters(ModelBuilder b,ICurrentUserContext u){ApplyTenantFilter<ManpowerRequisition>(b,u);ApplyTenantFilter<RecruitmentPipelineStage>(b,u);ApplyTenantFilter<JobOpening>(b,u);ApplyTenantFilter<JobOpeningHistory>(b,u);ApplyTenantFilter<Candidate>(b,u);ApplyTenantFilter<CandidateSkill>(b,u);ApplyTenantFilter<CandidateEducation>(b,u);ApplyTenantFilter<CandidateExperience>(b,u);ApplyTenantFilter<CandidateCertification>(b,u);ApplyTenantFilter<CandidateDocument>(b,u);ApplyTenantFilter<CandidateNote>(b,u);ApplyTenantFilter<CandidateActivity>(b,u);ApplyTenantFilter<JobApplication>(b,u);ApplyTenantFilter<CandidateStageHistory>(b,u);ApplyTenantFilter<InterviewRound>(b,u);ApplyTenantFilter<Interview>(b,u);ApplyTenantFilter<InterviewFeedback>(b,u);ApplyTenantFilter<AssessmentDefinition>(b,u);ApplyTenantFilter<CandidateAssessment>(b,u);ApplyTenantFilter<OfferTemplate>(b,u);ApplyTenantFilter<CandidateOffer>(b,u);ApplyTenantFilter<OfferVersion>(b,u);ApplyTenantFilter<PreJoiningProfile>(b,u);ApplyTenantFilter<OnboardingChecklist>(b,u);ApplyTenantFilter<OnboardingTask>(b,u);ApplyTenantFilter<BackgroundVerification>(b,u);ApplyTenantFilter<EmployeeReferral>(b,u);}
    private static void ApplyPerformanceFilters(ModelBuilder b,ICurrentUserContext u){ApplyTenantFilter<PerformanceCycle>(b,u);ApplyTenantFilter<CycleApplicability>(b,u);ApplyTenantFilter<CycleEmployeeAssignment>(b,u);ApplyTenantFilter<GoalLibraryItem>(b,u);ApplyTenantFilter<PerformanceGoal>(b,u);ApplyTenantFilter<GoalMilestone>(b,u);ApplyTenantFilter<GoalHistory>(b,u);ApplyTenantFilter<GoalComment>(b,u);ApplyTenantFilter<GoalAttachment>(b,u);ApplyTenantFilter<Competency>(b,u);ApplyTenantFilter<CompetencyLevel>(b,u);ApplyTenantFilter<DesignationCompetency>(b,u);ApplyTenantFilter<EmployeeCompetencyAssignment>(b,u);ApplyTenantFilter<PerformanceReview>(b,u);ApplyTenantFilter<ReviewerAssignment>(b,u);ApplyTenantFilter<ReviewSection>(b,u);ApplyTenantFilter<ReviewHistory>(b,u);ApplyTenantFilter<RatingScale>(b,u);ApplyTenantFilter<RatingLevel>(b,u);ApplyTenantFilter<RatingDistributionRule>(b,u);ApplyTenantFilter<CalibrationGroup>(b,u);ApplyTenantFilter<CalibrationEntry>(b,u);ApplyTenantFilter<CalibrationHistory>(b,u);ApplyTenantFilter<ContinuousFeedback>(b,u);ApplyTenantFilter<FeedbackRequest>(b,u);ApplyTenantFilter<OneToOneMeeting>(b,u);ApplyTenantFilter<OneToOneActionItem>(b,u);ApplyTenantFilter<PerformanceImprovementPlan>(b,u);ApplyTenantFilter<PipCheckpoint>(b,u);ApplyTenantFilter<DevelopmentPlan>(b,u);ApplyTenantFilter<DevelopmentAction>(b,u);ApplyTenantFilter<CriticalPosition>(b,u);ApplyTenantFilter<SuccessionCandidate>(b,u);}
    private static void ApplyLearningFilters(ModelBuilder b,ICurrentUserContext u){ApplyTenantFilter<LearningCourse>(b,u);ApplyTenantFilter<CourseVersion>(b,u);ApplyTenantFilter<CoursePrerequisite>(b,u);ApplyTenantFilter<CourseTarget>(b,u);ApplyTenantFilter<CourseModule>(b,u);ApplyTenantFilter<CourseLesson>(b,u);ApplyTenantFilter<TrainingProgramme>(b,u);ApplyTenantFilter<TrainingBatch>(b,u);ApplyTenantFilter<TrainingSession>(b,u);ApplyTenantFilter<SessionAttendance>(b,u);ApplyTenantFilter<LearningInstructor>(b,u);ApplyTenantFilter<TrainingVendor>(b,u);ApplyTenantFilter<LearningAssignment>(b,u);ApplyTenantFilter<CourseEnrollment>(b,u);ApplyTenantFilter<TrainingWaitlistEntry>(b,u);ApplyTenantFilter<CourseProgress>(b,u);ApplyTenantFilter<LessonProgress>(b,u);ApplyTenantFilter<EnrollmentHistory>(b,u);ApplyTenantFilter<QuestionBank>(b,u);ApplyTenantFilter<AssessmentQuestion>(b,u);ApplyTenantFilter<LearningAssessment>(b,u);ApplyTenantFilter<AssessmentAttempt>(b,u);ApplyTenantFilter<AssessmentAnswer>(b,u);ApplyTenantFilter<AssessmentResultHistory>(b,u);ApplyTenantFilter<CertificateTemplate>(b,u);ApplyTenantFilter<LearningCertificate>(b,u);ApplyTenantFilter<CertificateDownload>(b,u);ApplyTenantFilter<LearningSkill>(b,u);ApplyTenantFilter<SkillProficiencyLevel>(b,u);ApplyTenantFilter<EmployeeLearningSkill>(b,u);ApplyTenantFilter<CertificationDefinition>(b,u);ApplyTenantFilter<EmployeeCertificationRecord>(b,u);ApplyTenantFilter<SkillCertificationHistory>(b,u);ApplyTenantFilter<LearningPath>(b,u);ApplyTenantFilter<LearningPathCourse>(b,u);ApplyTenantFilter<LearningPathEnrollment>(b,u);ApplyTenantFilter<TrainingRequest>(b,u);ApplyTenantFilter<TrainingRequestHistory>(b,u);ApplyTenantFilter<LearningFeedback>(b,u);}

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var performanceChanges = ChangeTracker.Entries<AuditableEntity>()
            .Where(x => x.Entity.GetType().Namespace == typeof(PerformanceCycle).Namespace &&
                        x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(x => new { Entity = x.Entity, x.State, TenantId = (x.Entity as ITenantEntity)?.TenantId })
            .ToArray();
        var learningChanges = ChangeTracker.Entries<AuditableEntity>()
            .Where(x => x.Entity.GetType().Namespace == typeof(LearningCourse).Namespace && x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(x => new { Entity = x.Entity, x.State, TenantId = (x.Entity as ITenantEntity)?.TenantId }).ToArray();
        var enterpriseChanges=ChangeTracker.Entries<AuditableEntity>().Where(x=>x.Entity.GetType().Namespace==typeof(EnterpriseAsset).Namespace&&x.State is EntityState.Added or EntityState.Modified or EntityState.Deleted).Select(x=>new{Entity=x.Entity,x.State,TenantId=(x.Entity as ITenantEntity)?.TenantId}).ToArray();
        foreach (var change in performanceChanges)
            AuditLogs.Add(new AuditLog
            {
                TenantId = change.TenantId,
                UserId = currentUser.UserId,
                Action = $"Performance.{change.Entity.GetType().Name}.{change.State}",
                EntityType = change.Entity.GetType().Name,
                EntityId = change.Entity.Id.ToString(),
                Data = null,
                OccurredAt = now
            });
        foreach (var change in learningChanges) AuditLogs.Add(new AuditLog { TenantId=change.TenantId,UserId=currentUser.UserId,Action=$"Learning.{change.Entity.GetType().Name}.{change.State}",EntityType=change.Entity.GetType().Name,EntityId=change.Entity.Id.ToString(),Data=null,OccurredAt=now });
        foreach(var change in enterpriseChanges)AuditLogs.Add(new AuditLog{TenantId=change.TenantId,UserId=currentUser.UserId,Action=$"Enterprise.{change.Entity.GetType().Name}.{change.State}",EntityType=change.Entity.GetType().Name,EntityId=change.Entity.Id.ToString(),Data=null,OccurredAt=now});
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = currentUser.UserId;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = currentUser.UserId;
                entry.Entity.ConcurrencyToken = Guid.NewGuid();
            }
            else if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = currentUser.UserId;
                entry.Entity.ConcurrencyToken = Guid.NewGuid();
            }
        }

        foreach (var entry in ChangeTracker.Entries<ApplicationUser>())
        {
            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.IsActive = false;
                entry.Entity.UpdatedAt = now;
                entry.Entity.ConcurrencyToken = Guid.NewGuid();
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.ConcurrencyToken = Guid.NewGuid();
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
