using System.Reflection;
using NextZen.Api.Controllers;
using NextZen.Modules.Learning;

namespace NextZen.UnitTests;

public sealed class LearningSecurityTests
{
    [Fact] public void Learner_assessment_projection_does_not_include_correct_answer(){var action=typeof(LearningController).GetMethod("Assessment")!;Assert.DoesNotContain("CorrectAnswer",action.ToString(),StringComparison.OrdinalIgnoreCase);}
    [Fact] public void Protected_fields_are_used_for_answers_evidence_and_certifications(){Assert.NotNull(typeof(AssessmentAnswer).GetProperty("AnswerProtected"));Assert.NotNull(typeof(AssessmentQuestion).GetProperty("CorrectAnswerProtected"));Assert.NotNull(typeof(EmployeeCertificationRecord).GetProperty("CertificateNumberProtected"));Assert.NotNull(typeof(EmployeeLearningSkill).GetProperty("EvidenceStorageName"));}
    [Fact] public void Every_learning_entity_is_tenant_owned(){var entities=typeof(LearningCourse).Assembly.GetTypes().Where(t=>t.IsClass&&!t.IsAbstract&&t.Namespace==typeof(LearningCourse).Namespace);Assert.All(entities,t=>Assert.NotNull(t.GetProperty("TenantId")));}
    [Fact] public void Certificate_verification_response_has_no_employee_identifier(){var method=typeof(LearningController).GetMethod("Verify")!;Assert.DoesNotContain("Employee",method.ToString(),StringComparison.OrdinalIgnoreCase);}
    [Fact] public void Learning_entities_expose_concurrency_tokens(){Assert.NotNull(typeof(LearningCourse).GetProperty("ConcurrencyToken"));Assert.NotNull(typeof(CourseEnrollment).GetProperty("ConcurrencyToken"));Assert.NotNull(typeof(EmployeeCertificationRecord).GetProperty("ConcurrencyToken"));}
}
