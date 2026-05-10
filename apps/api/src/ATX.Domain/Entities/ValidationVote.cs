namespace ATX.Domain.Entities;

public sealed class ValidationVote
{
    public Guid Id { get; set; }

    public Guid CheckInId { get; set; }

    public Guid ValidatorId { get; set; }

    public bool IsPositive { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
