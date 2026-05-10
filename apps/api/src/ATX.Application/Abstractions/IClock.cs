namespace ATX.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
