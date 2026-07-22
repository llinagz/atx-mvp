namespace ATX.Application.Services;

public interface IMediaService
{
    Task<string> ResolveAsync(string reference, CancellationToken cancellationToken);
}
