namespace ATX.Domain.Entities;

public sealed class Profile
{
    public Guid Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string? FullName { get; set; }

    public string? AvatarUrl { get; set; }

    public string? City { get; set; }

    public DateTimeOffset UpdatedAt { get; set; }
}
