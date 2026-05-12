using Microsoft.IdentityModel.Tokens;

namespace ATX.Api.Auth;

internal sealed class SupabaseJwksSigningKeyResolver
{
    private static readonly HttpClient HttpClient = new();
    private readonly SemaphoreSlim refreshLock = new(1, 1);
    private readonly string jwksUrl;
    private JsonWebKeySet? cachedKeys;
    private DateTimeOffset refreshAfter = DateTimeOffset.MinValue;

    public SupabaseJwksSigningKeyResolver(string jwksUrl)
    {
        this.jwksUrl = jwksUrl;
    }

    public IEnumerable<SecurityKey> Resolve(string? kid)
    {
        var keys = GetKeysAsync().GetAwaiter().GetResult();
        return string.IsNullOrWhiteSpace(kid)
            ? keys.Keys
            : keys.Keys.Where(key => string.Equals(key.Kid, kid, StringComparison.Ordinal));
    }

    private async Task<JsonWebKeySet> GetKeysAsync()
    {
        if (cachedKeys is not null && DateTimeOffset.UtcNow < refreshAfter)
        {
            return cachedKeys;
        }

        await refreshLock.WaitAsync();
        try
        {
            if (cachedKeys is not null && DateTimeOffset.UtcNow < refreshAfter)
            {
                return cachedKeys;
            }

            var json = await HttpClient.GetStringAsync(jwksUrl);
            cachedKeys = new JsonWebKeySet(json);
            refreshAfter = DateTimeOffset.UtcNow.AddMinutes(10);
            return cachedKeys;
        }
        finally
        {
            refreshLock.Release();
        }
    }
}
