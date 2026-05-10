namespace ATX.Application.Abstractions;

public interface ICurrentUserContext
{
    Guid UserId { get; }

    string? Email { get; }
}
