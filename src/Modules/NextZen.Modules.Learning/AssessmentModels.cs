using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class QuestionBank : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "General";
    public bool IsActive { get; set; } = true;
    public ICollection<AssessmentQuestion> Questions { get; set; } = [];
}

public sealed class AssessmentQuestion : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid QuestionBankId { get; set; }
    public string Type { get; set; } = "MultipleChoice";
    public string Prompt { get; set; } = "";
    public string OptionsJson { get; set; } = "[]";
    public string CorrectAnswerProtected { get; set; } = "";
    public decimal Marks { get; set; }
    public decimal NegativeMarks { get; set; }
    public string? PracticalReference { get; set; }
    public bool RequiresManualEvaluation { get; set; }
}

public sealed class LearningAssessment : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CourseId { get; set; }
    public Guid QuestionBankId { get; set; }
    public string Name { get; set; } = "";
    public decimal PassingPercent { get; set; }
    public int AttemptLimit { get; set; }
    public int TimeLimitMinutes { get; set; }
    public bool RandomizeQuestions { get; set; }
    public bool RandomizeAnswers { get; set; }
    public DateTimeOffset? AvailableFromUtc { get; set; }
    public DateTimeOffset? AvailableToUtc { get; set; }
    public string RetakeRuleJson { get; set; } = "{}";
    public bool IsPublished { get; set; }
}

public sealed class AssessmentAttempt : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid AssessmentId { get; set; }
    public Guid EnrollmentId { get; set; }
    public int AttemptNumber { get; set; }
    public DateTimeOffset StartedAtUtc { get; set; }
    public DateTimeOffset? SubmittedAtUtc { get; set; }
    public string Status { get; set; } = "InProgress";
    public decimal? Score { get; set; }
    public decimal? Percentage { get; set; }
    public bool? Passed { get; set; }
    public bool RequiresManualEvaluation { get; set; }
    public ICollection<AssessmentAnswer> Answers { get; set; } = [];
}

public sealed class AssessmentAnswer : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid AttemptId { get; set; }
    public Guid QuestionId { get; set; }
    public string AnswerProtected { get; set; } = "";
    public bool? IsCorrect { get; set; }
    public decimal? AwardedMarks { get; set; }
    public string? EvaluatorComment { get; set; }
    public Guid? EvaluatedByUserId { get; set; }
    public DateTimeOffset? EvaluatedAtUtc { get; set; }
}

public sealed class AssessmentResultHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid AttemptId { get; set; }
    public decimal? PreviousScore { get; set; }
    public decimal NewScore { get; set; }
    public string Reason { get; set; } = "";
}
