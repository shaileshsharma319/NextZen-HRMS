using Microsoft.EntityFrameworkCore;
using NextZen.Modules.Learning;
using NextZen.Modules.Organization;
using NextZen.Shared;

namespace NextZen.Infrastructure.Persistence.Configurations;

internal static class Stage9Configuration
{
    internal static void Configure(ModelBuilder b)
    {
        Map<LearningCourse>(b,"learning_courses"); Map<CourseVersion>(b,"learning_course_versions"); Map<CoursePrerequisite>(b,"learning_course_prerequisites"); Map<CourseTarget>(b,"learning_course_targets"); Map<CourseModule>(b,"learning_modules"); Map<CourseLesson>(b,"learning_lessons");
        Map<TrainingProgramme>(b,"learning_programmes"); Map<TrainingBatch>(b,"learning_batches"); Map<TrainingSession>(b,"learning_sessions"); Map<SessionAttendance>(b,"learning_attendance"); Map<LearningInstructor>(b,"learning_instructors"); Map<TrainingVendor>(b,"learning_vendors");
        Map<LearningAssignment>(b,"learning_assignments"); Map<CourseEnrollment>(b,"learning_enrolments"); Map<TrainingWaitlistEntry>(b,"learning_waitlist"); Map<CourseProgress>(b,"learning_course_progress"); Map<ModuleProgress>(b,"learning_module_progress"); Map<LessonProgress>(b,"learning_lesson_progress"); Map<LearningContentAccess>(b,"learning_content_access"); Map<EnrollmentHistory>(b,"learning_enrolment_history");
        Map<QuestionBank>(b,"learning_question_banks"); Map<AssessmentQuestion>(b,"learning_questions"); Map<LearningAssessment>(b,"learning_assessments"); Map<AssessmentAttempt>(b,"learning_assessment_attempts"); Map<AssessmentAnswer>(b,"learning_assessment_answers"); Map<AssessmentResultHistory>(b,"learning_assessment_result_history");
        Map<CertificateTemplate>(b,"learning_certificate_templates"); Map<LearningCertificate>(b,"learning_certificates"); Map<CertificateDownload>(b,"learning_certificate_downloads");
        Map<LearningSkill>(b,"learning_skills"); Map<SkillProficiencyLevel>(b,"learning_skill_levels"); Map<EmployeeLearningSkill>(b,"learning_employee_skills"); Map<CertificationDefinition>(b,"learning_certification_catalogue"); Map<EmployeeCertificationRecord>(b,"learning_employee_certifications"); Map<SkillCertificationHistory>(b,"learning_skill_certification_history");
        Map<LearningPath>(b,"learning_paths"); Map<LearningPathCourse>(b,"learning_path_courses"); Map<LearningPathEnrollment>(b,"learning_path_enrolments"); Map<TrainingRequest>(b,"learning_training_requests"); Map<TrainingRequestHistory>(b,"learning_training_request_history"); Map<LearningFeedback>(b,"learning_feedback");
        Indexes(b); Relationships(b); Conventions(b);
    }
    private static void Map<T>(ModelBuilder b,string table) where T:AuditableEntity
    { b.Entity<T>().ToTable(table); b.Entity<T>().Property(x=>x.ConcurrencyToken).IsConcurrencyToken(); b.Entity<T>().HasOne<Tenant>().WithMany().HasForeignKey("TenantId").OnDelete(DeleteBehavior.Restrict); }
    private static void Indexes(ModelBuilder b)
    {
        b.Entity<LearningCourse>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique(); b.Entity<CourseVersion>().HasIndex(x=>new{x.TenantId,x.CourseId,x.Version}).IsUnique(); b.Entity<CoursePrerequisite>().HasIndex(x=>new{x.TenantId,x.CourseId,x.PrerequisiteCourseId}).IsUnique();
        b.Entity<TrainingProgramme>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique(); b.Entity<TrainingBatch>().HasIndex(x=>new{x.TenantId,x.ProgrammeId,x.Code}).IsUnique(); b.Entity<TrainingSession>().HasIndex(x=>new{x.TenantId,x.StartsAtUtc});
        b.Entity<CourseEnrollment>().HasIndex(x=>new{x.TenantId,x.CourseId,x.EmployeeId,x.EnrollmentNumber}).IsUnique(); b.Entity<TrainingWaitlistEntry>().HasIndex(x=>new{x.TenantId,x.BatchId,x.EmployeeId,x.Status}); b.Entity<CourseProgress>().HasIndex(x=>new{x.TenantId,x.EnrollmentId}).IsUnique(); b.Entity<ModuleProgress>().HasIndex(x=>new{x.TenantId,x.EnrollmentId,x.ModuleId}).IsUnique(); b.Entity<LessonProgress>().HasIndex(x=>new{x.TenantId,x.EnrollmentId,x.LessonId}).IsUnique(); b.Entity<LearningContentAccess>().HasIndex(x=>new{x.TenantId,x.LessonId,x.AccessedAtUtc});
        b.Entity<AssessmentAttempt>().HasIndex(x=>new{x.TenantId,x.AssessmentId,x.EnrollmentId,x.AttemptNumber}).IsUnique(); b.Entity<AssessmentAnswer>().HasIndex(x=>new{x.TenantId,x.AttemptId,x.QuestionId}).IsUnique();
        b.Entity<LearningCertificate>().HasIndex(x=>new{x.TenantId,x.CertificateNumber}).IsUnique(); b.Entity<LearningCertificate>().HasIndex(x=>new{x.VerificationCodePrefix,x.Status});
        b.Entity<LearningSkill>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique(); b.Entity<EmployeeLearningSkill>().HasIndex(x=>new{x.TenantId,x.EmployeeId,x.SkillId}).IsUnique(); b.Entity<CertificationDefinition>().HasIndex(x=>new{x.TenantId,x.Code}).IsUnique();
        b.Entity<LearningPath>().HasIndex(x=>new{x.TenantId,x.Code,x.Version}).IsUnique(); b.Entity<LearningFeedback>().HasIndex(x=>new{x.TenantId,x.CourseId,x.CreatedAt});
    }
    private static void Relationships(ModelBuilder b)
    {
        b.Entity<LearningCourse>().HasMany(x=>x.Versions).WithOne().HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Cascade); b.Entity<CourseVersion>().HasMany(x=>x.Modules).WithOne().HasForeignKey(x=>x.CourseVersionId).OnDelete(DeleteBehavior.Cascade); b.Entity<CourseModule>().HasMany(x=>x.Lessons).WithOne().HasForeignKey(x=>x.ModuleId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<CoursePrerequisite>().HasOne<LearningCourse>().WithMany().HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Cascade); b.Entity<CoursePrerequisite>().HasOne<LearningCourse>().WithMany().HasForeignKey(x=>x.PrerequisiteCourseId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<TrainingProgramme>().HasOne<LearningCourse>().WithMany().HasForeignKey(x=>x.CourseId).OnDelete(DeleteBehavior.Restrict); b.Entity<TrainingBatch>().HasOne<TrainingProgramme>().WithMany().HasForeignKey(x=>x.ProgrammeId).OnDelete(DeleteBehavior.Cascade); b.Entity<TrainingBatch>().HasMany(x=>x.Sessions).WithOne().HasForeignKey(x=>x.BatchId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<AssessmentQuestion>().HasOne<QuestionBank>().WithMany(x=>x.Questions).HasForeignKey(x=>x.QuestionBankId).OnDelete(DeleteBehavior.Cascade); b.Entity<AssessmentAttempt>().HasMany(x=>x.Answers).WithOne().HasForeignKey(x=>x.AttemptId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<LearningSkill>().HasMany(x=>x.Levels).WithOne().HasForeignKey(x=>x.SkillId).OnDelete(DeleteBehavior.Cascade); b.Entity<LearningPath>().HasMany(x=>x.Courses).WithOne().HasForeignKey(x=>x.PathId).OnDelete(DeleteBehavior.Cascade);
    }
    private static void Conventions(ModelBuilder b)
    {
        foreach(var entity in b.Model.GetEntityTypes().Where(x=>x.ClrType.Namespace==typeof(LearningCourse).Namespace)) foreach(var property in entity.GetProperties())
        { if(property.ClrType==typeof(decimal)||property.ClrType==typeof(decimal?)){property.SetPrecision(18);property.SetScale(4);} if(property.ClrType==typeof(string)&&property.GetMaxLength()==null)property.SetMaxLength(property.Name.Contains("Protected")||property.Name.EndsWith("Json")||property.Name.Contains("Description")||property.Name.Contains("Template")?16000:500); }
    }
}
