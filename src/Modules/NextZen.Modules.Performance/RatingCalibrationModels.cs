using NextZen.Shared;

namespace NextZen.Modules.Performance;

public sealed class RatingScale : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = "";
    public string Code { get; set; } = "";
    public decimal MinimumScore { get; set; }
    public decimal MaximumScore { get; set; }
    public int DecimalPlaces { get; set; } = 2;
    public string NormalizationMethod { get; set; } = "None";
    public bool IsActive { get; set; } = true;
    public ICollection<RatingLevel> Levels { get; set; } = [];
}

public sealed class RatingLevel : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid RatingScaleId { get; set; }
    public string Label { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal MinimumScore { get; set; }
    public decimal MaximumScore { get; set; }
    public int SortOrder { get; set; }
}

public sealed class RatingDistributionRule : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CycleId { get; set; }
    public Guid RatingLevelId { get; set; }
    public decimal MinimumPercent { get; set; }
    public decimal MaximumPercent { get; set; }
}

public sealed class CalibrationGroup : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CycleId { get; set; }
    public string Name { get; set; } = "";
    public Guid? DepartmentId { get; set; }
    public Guid? ManagerEmployeeId { get; set; }
    public DateTimeOffset ScheduledAtUtc { get; set; }
    public string TimeZoneId { get; set; } = "Asia/Kolkata";
    public string Status { get; set; } = "Draft";
    public bool IsLocked { get; set; }
}

public sealed class CalibrationEntry : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CalibrationGroupId { get; set; }
    public Guid ReviewId { get; set; }
    public decimal PreCalibrationScore { get; set; }
    public decimal? ProposedScore { get; set; }
    public decimal? FinalScore { get; set; }
    public Guid? FinalRatingLevelId { get; set; }
    public string? Comment { get; set; }
    public string? ChangeReason { get; set; }
}

public sealed class CalibrationHistory : AuditableEntity, ITenantEntity
{
    public Guid TenantId { get; set; }
    public Guid CalibrationEntryId { get; set; }
    public decimal? PreviousScore { get; set; }
    public decimal NewScore { get; set; }
    public string Reason { get; set; } = "";
}
