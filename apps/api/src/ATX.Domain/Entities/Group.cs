namespace ATX.Domain.Entities;

public sealed class Group
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public Guid CreatorId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
}
