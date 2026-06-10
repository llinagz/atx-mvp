namespace ATX.Domain.Entities;

public sealed class GroupInvite
{
    public Guid Id { get; set; }

    public Guid GroupId { get; set; }

    public string TokenHash { get; set; } = string.Empty;

    public Guid CreatedBy { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ExpiresAt { get; set; }

    public bool IsRevoked { get; set; }

    public DateTimeOffset? ConsumedAt { get; set; }

    public Guid? ConsumedBy { get; set; }
}
