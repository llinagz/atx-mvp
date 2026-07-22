using ATX.Application.Abstractions;

namespace ATX.Services;

internal static class StoredMedia
{
    public static async Task DeleteReplacedAsync(IMediaSigner? signer, string? previous, string? next, CancellationToken cancellationToken)
    {
        if (signer is null || previous == next || !TryParse(previous, out var bucket, out var path)) return;
        await signer.DeleteAsync(bucket, path, cancellationToken);
    }

    private static bool TryParse(string? value, out string bucket, out string path)
    {
        bucket = path = string.Empty;
        if (string.IsNullOrWhiteSpace(value) || !value.StartsWith("storage://", StringComparison.Ordinal)) return false;
        var remainder = value["storage://".Length..];
        var separator = remainder.IndexOf('/');
        if (separator <= 0 || separator == remainder.Length - 1) return false;
        bucket = remainder[..separator]; path = remainder[(separator + 1)..];
        return true;
    }
}
