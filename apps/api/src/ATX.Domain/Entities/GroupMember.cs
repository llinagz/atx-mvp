using ATX.Domain.Enums;

namespace ATX.Domain.Entities;

public sealed class GroupMember
{
    public Guid GroupId { get; set; }

    public Guid UserId { get; set; }

    public MemberRole Role { get; set; }

    public int TotalPoints { get; set; }

    public DateTimeOffset JoinedAt { get; set; }
}
