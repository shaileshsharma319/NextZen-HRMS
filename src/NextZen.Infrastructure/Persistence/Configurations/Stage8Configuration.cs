using Microsoft.EntityFrameworkCore;
using NextZen.Modules.Employees;
using NextZen.Modules.Organization;
using NextZen.Modules.Performance;
using NextZen.Shared;

namespace NextZen.Infrastructure.Persistence.Configurations;

internal static class Stage8Configuration
{
    internal static void Configure(ModelBuilder b)
    {
        Map<PerformanceCycle>(b,"performance_cycles"); Map<CycleApplicability>(b,"performance_cycle_applicability"); Map<CycleEmployeeAssignment>(b,"performance_cycle_assignments");
        Map<GoalLibraryItem>(b,"performance_goal_library"); Map<PerformanceGoal>(b,"performance_goals"); Map<GoalMilestone>(b,"performance_goal_milestones"); Map<GoalHistory>(b,"performance_goal_history"); Map<GoalComment>(b,"performance_goal_comments"); Map<GoalAttachment>(b,"performance_goal_attachments");
        Map<Competency>(b,"performance_competencies"); Map<CompetencyLevel>(b,"performance_competency_levels"); Map<DesignationCompetency>(b,"performance_designation_competencies"); Map<EmployeeCompetencyAssignment>(b,"performance_employee_competencies");
        Map<PerformanceReview>(b,"performance_reviews"); Map<ReviewerAssignment>(b,"performance_reviewers"); Map<ReviewSection>(b,"performance_review_sections"); Map<ReviewHistory>(b,"performance_review_history");
        Map<RatingScale>(b,"performance_rating_scales"); Map<RatingLevel>(b,"performance_rating_levels"); Map<RatingDistributionRule>(b,"performance_rating_distribution_rules"); Map<CalibrationGroup>(b,"performance_calibration_groups"); Map<CalibrationEntry>(b,"performance_calibration_entries"); Map<CalibrationHistory>(b,"performance_calibration_history");
        Map<ContinuousFeedback>(b,"performance_feedback"); Map<FeedbackRequest>(b,"performance_feedback_requests"); Map<OneToOneMeeting>(b,"performance_one_to_one_meetings"); Map<OneToOneActionItem>(b,"performance_one_to_one_actions");
        Map<PerformanceImprovementPlan>(b,"performance_improvement_plans"); Map<PipCheckpoint>(b,"performance_pip_checkpoints"); Map<DevelopmentPlan>(b,"performance_development_plans"); Map<DevelopmentAction>(b,"performance_development_actions"); Map<CriticalPosition>(b,"performance_critical_positions"); Map<SuccessionCandidate>(b,"performance_succession_candidates");
        Indexes(b); Relationships(b); Conventions(b);
    }

    private static void Map<T>(ModelBuilder b,string table) where T:AuditableEntity
    {
        b.Entity<T>().ToTable(table);
        b.Entity<T>().Property(x=>x.ConcurrencyToken).IsConcurrencyToken();
        b.Entity<T>().HasOne<Tenant>().WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict);
    }

    private static void Indexes(ModelBuilder b)
    {
        b.Entity<PerformanceCycle>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique();
        b.Entity<PerformanceCycle>().HasIndex(x=>new{x.TenantId,x.Status,x.StartDate,x.EndDate});
        b.Entity<CycleEmployeeAssignment>().HasIndex(x=>new{x.TenantId,x.CycleId,x.EmployeeId}).IsUnique();
        b.Entity<GoalLibraryItem>().HasIndex(x=>new{x.TenantId,x.CompanyId,x.Name}).IsUnique();
        b.Entity<PerformanceGoal>().HasIndex(x=>new{x.TenantId,x.CycleId,x.EmployeeId,x.Status});
        b.Entity<GoalHistory>().HasIndex(x=>new{x.TenantId,x.GoalId,x.Revision}).IsUnique();
        b.Entity<Competency>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique();
        b.Entity<CompetencyLevel>().HasIndex(x=>new{x.TenantId,x.CompetencyId,x.Level}).IsUnique();
        b.Entity<DesignationCompetency>().HasIndex(x=>new{x.TenantId,x.DesignationId,x.CompetencyId,x.EffectiveFrom}).IsUnique();
        b.Entity<EmployeeCompetencyAssignment>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.CompetencyId,x.EffectiveFrom}).IsUnique();
        b.Entity<PerformanceReview>().HasIndex(x=>new{x.TenantId,x.CycleId,x.EmployeeId}).IsUnique();
        b.Entity<ReviewerAssignment>().HasIndex(x=>new{x.TenantId,x.ReviewId,x.ReviewerEmployeeId,x.ReviewerType}).IsUnique();
        b.Entity<RatingScale>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique();
        b.Entity<RatingLevel>().HasIndex(x=>new{x.TenantId,x.RatingScaleId,x.SortOrder}).IsUnique();
        b.Entity<CalibrationEntry>().HasIndex(x=>new{x.TenantId,x.CalibrationGroupId,x.ReviewId}).IsUnique();
        b.Entity<ContinuousFeedback>().HasIndex(x=>new{x.TenantId,x.ToEmployeeId,x.CreatedAt});
        b.Entity<OneToOneMeeting>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.ManagerEmployeeId,x.ScheduledAtUtc});
        b.Entity<PerformanceImprovementPlan>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.Status});
        b.Entity<DevelopmentPlan>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.Status});
        b.Entity<CriticalPosition>().HasIndex(x=>new{x.TenantId,x.DesignationId,x.DepartmentId}).IsUnique();
        b.Entity<SuccessionCandidate>().HasIndex(x=>new{x.TenantId,x.CriticalPositionId,x.EmployeeId}).IsUnique();
    }

    private static void Relationships(ModelBuilder b)
    {
        b.Entity<PerformanceCycle>().HasOne<Company>().WithMany().HasForeignKey(x=>x.CompanyId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CycleApplicability>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<CycleEmployeeAssignment>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CycleEmployeeAssignment>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceGoal>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceGoal>().HasOne<PerformanceGoal>().WithMany().HasForeignKey(x=>x.ParentGoalId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceGoal>().HasMany(x=>x.Milestones).WithOne().HasForeignKey(x=>x.GoalId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<GoalHistory>().HasOne<PerformanceGoal>().WithMany().HasForeignKey(x=>x.GoalId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<GoalComment>().HasOne<PerformanceGoal>().WithMany().HasForeignKey(x=>x.GoalId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<GoalAttachment>().HasOne<PerformanceGoal>().WithMany().HasForeignKey(x=>x.GoalId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Competency>().HasMany(x=>x.Levels).WithOne().HasForeignKey(x=>x.CompetencyId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<DesignationCompetency>().HasOne<Designation>().WithMany().HasForeignKey(x=>x.DesignationId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<DesignationCompetency>().HasOne<Competency>().WithMany().HasForeignKey(x=>x.CompetencyId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeCompetencyAssignment>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<EmployeeCompetencyAssignment>().HasOne<Competency>().WithMany().HasForeignKey(x=>x.CompetencyId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceReview>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceReview>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceReview>().HasMany(x=>x.Reviewers).WithOne().HasForeignKey(x=>x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<PerformanceReview>().HasMany(x=>x.Sections).WithOne().HasForeignKey(x=>x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ReviewerAssignment>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.ReviewerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReviewSection>().HasOne<ReviewerAssignment>().WithMany().HasForeignKey(x=>x.ReviewerAssignmentId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ReviewHistory>().HasOne<PerformanceReview>().WithMany().HasForeignKey(x=>x.ReviewId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<RatingScale>().HasMany(x=>x.Levels).WithOne().HasForeignKey(x=>x.RatingScaleId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<RatingDistributionRule>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<RatingDistributionRule>().HasOne<RatingLevel>().WithMany().HasForeignKey(x=>x.RatingLevelId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CalibrationGroup>().HasOne<PerformanceCycle>().WithMany().HasForeignKey(x=>x.CycleId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CalibrationEntry>().HasOne<CalibrationGroup>().WithMany().HasForeignKey(x=>x.CalibrationGroupId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<CalibrationEntry>().HasOne<PerformanceReview>().WithMany().HasForeignKey(x=>x.ReviewId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CalibrationHistory>().HasOne<CalibrationEntry>().WithMany().HasForeignKey(x=>x.CalibrationEntryId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<ContinuousFeedback>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.FromEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<ContinuousFeedback>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.ToEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<FeedbackRequest>().HasOne<ContinuousFeedback>().WithMany().HasForeignKey(x=>x.FeedbackId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<OneToOneMeeting>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OneToOneMeeting>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.ManagerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OneToOneMeeting>().HasMany(x=>x.ActionItems).WithOne().HasForeignKey(x=>x.MeetingId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<OneToOneActionItem>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.OwnerEmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceImprovementPlan>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<PerformanceImprovementPlan>().HasMany(x=>x.Checkpoints).WithOne().HasForeignKey(x=>x.PipId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<DevelopmentPlan>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<DevelopmentPlan>().HasMany(x=>x.Actions).WithOne().HasForeignKey(x=>x.DevelopmentPlanId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<CriticalPosition>().HasOne<Designation>().WithMany().HasForeignKey(x=>x.DesignationId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<CriticalPosition>().HasMany(x=>x.Successors).WithOne().HasForeignKey(x=>x.CriticalPositionId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<SuccessionCandidate>().HasOne<Employee>().WithMany().HasForeignKey(x=>x.EmployeeId).OnDelete(DeleteBehavior.Restrict);
    }

    private static void Conventions(ModelBuilder b)
    {
        foreach(var e in b.Model.GetEntityTypes().Where(x=>x.ClrType.Namespace==typeof(PerformanceCycle).Namespace))
        foreach(var p in e.GetProperties())
        {
            if(p.ClrType==typeof(decimal)||p.ClrType==typeof(decimal?)){p.SetPrecision(18);p.SetScale(4);}
            if(p.ClrType==typeof(string)&&p.GetMaxLength()==null)
                p.SetMaxLength(p.Name.Contains("Protected")||p.Name.EndsWith("Json")||p.Name.Contains("Notes")||p.Name.Contains("Description")||p.Name.Contains("Content")?16000:500);
        }
    }
}
