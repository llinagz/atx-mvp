namespace ATX.Application.Abstractions;

public interface IMediaSigner
{
    Task<string> CreateSignedUrlAsync(string bucket, string path, CancellationToken cancellationToken);

    Task DeleteAsync(string bucket, string path, CancellationToken cancellationToken);
}
