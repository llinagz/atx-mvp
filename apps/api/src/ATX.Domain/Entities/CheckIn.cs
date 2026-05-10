using ATX.Domain.Enums;

namespace ATX.Domain.Entities;

public sealed class CheckIn
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid EventId { get; set; }

    public Guid GroupId { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public CheckInStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ResolvedAt { get; set; }

    public bool PointsAwarded { get; set; }
}
