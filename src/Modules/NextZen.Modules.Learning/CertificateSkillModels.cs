using NextZen.Shared;

namespace NextZen.Modules.Learning;

public sealed class CertificateTemplate : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = "";
    public string Prefix { get; set; } = "CERT";
    public string BodyTemplate { get; set; } = "";
    public bool PasswordProtected { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class LearningCertificate : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid TemplateId { get; set; }
    public Guid CourseId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid EnrollmentId { get; set; }
    public string CertificateNumber { get; set; } = "";
    public string VerificationCodeHash { get; set; } = "";
    public string VerificationCodePrefix { get; set; } = "";
    public DateOnly IssuedOn { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public string Status { get; set; } = "Issued";
    public Guid? PreviousCertificateId { get; set; }
    public string? DocumentStorageName { get; set; }
    public DateTimeOffset? RevokedAtUtc { get; set; }
    public string? RevocationReason { get; set; }
}

public sealed class CertificateDownload : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CertificateId { get; set; }
    public Guid? DownloadedByUserId { get; set; }
    public DateTimeOffset DownloadedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string? IpAddress { get; set; }
}

public sealed class LearningSkill : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "General";
    public string Description { get; set; } = "";
    public bool IsActive { get; set; } = true;
    public ICollection<SkillProficiencyLevel> Levels { get; set; } = [];
}

public sealed class SkillProficiencyLevel : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid SkillId { get; set; }
    public int Level { get; set; }
    public string Label { get; set; } = "";
    public string Description { get; set; } = "";
}

public sealed class EmployeeLearningSkill : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid SkillId { get; set; }
    public int ProficiencyLevel { get; set; }
    public string Source { get; set; } = "SelfDeclared";
    public string ValidationStatus { get; set; } = "Pending";
    public Guid? ValidatedByEmployeeId { get; set; }
    public DateTimeOffset? ValidatedAtUtc { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public string? EvidenceStorageName { get; set; }
    public string? EvidenceFileName { get; set; }
    public string? EvidenceContentType { get; set; }
    public string? EvidenceSha256 { get; set; }
}

public sealed class CertificationDefinition : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string IssuingAuthority { get; set; } = "";
    public int? ValidityMonths { get; set; }
    public int RenewalReminderDays { get; set; } = 30;
    public bool IsActive { get; set; } = true;
}

public sealed class EmployeeCertificationRecord : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid EmployeeId { get; set; }
    public Guid CertificationId { get; set; }
    public string CertificateNumberProtected { get; set; } = "";
    public DateOnly IssuedOn { get; set; }
    public DateOnly? ExpiresOn { get; set; }
    public string VerificationStatus { get; set; } = "Pending";
    public Guid? VerifiedByUserId { get; set; }
    public DateTimeOffset? VerifiedAtUtc { get; set; }
    public string? DocumentStorageName { get; set; }
    public string? DocumentSha256 { get; set; }
}

public sealed class SkillCertificationHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string EntityType { get; set; } = "Skill";
    public Guid EntityId { get; set; }
    public string Action { get; set; } = "";
    public string SnapshotJson { get; set; } = "{}";
}
