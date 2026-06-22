namespace ATX.Domain.Entities;

public sealed class AtxEvent
{
    public Guid Id { get; set; }

    public Guid GroupId { get; set; }

    public Guid CreatedByUserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public int PointsReward { get; set; }

    public bool IsActive { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public short CheckInCloseDayOffset { get; set; }

    public TimeOnly CheckInCloseTime { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
