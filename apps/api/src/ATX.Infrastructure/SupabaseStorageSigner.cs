using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using ATX.Application.Abstractions;
using Microsoft.Extensions.Configuration;

namespace ATX.Infrastructure;

internal sealed class SupabaseStorageSigner : IMediaSigner
{
    private readonly HttpClient client;

    public SupabaseStorageSigner(HttpClient client, IConfiguration configuration)
    {
        var url = Environment.GetEnvironmentVariable("SUPABASE_URL") ?? configuration["Supabase:Url"];
        var key = Environment.GetEnvironmentVariable("SUPABASE_SERVICE_ROLE_KEY") ?? configuration["Supabase:ServiceRoleKey"];
        if (string.IsNullOrWhiteSpace(url) || string.IsNullOrWhiteSpace(key)) throw new InvalidOperationException("Configure SUPABASE_URL and SUPABASE_SERVICE_ROLE_KEY for private media.");
        client.BaseAddress = new Uri(url.TrimEnd('/') + "/storage/v1/");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", key);
        client.DefaultRequestHeaders.Add("apikey", key);
        this.client = client;
    }

    public async Task<string> CreateSignedUrlAsync(string bucket, string path, CancellationToken cancellationToken)
    {
        using var response = await client.PostAsJsonAsync($"object/sign/{Uri.EscapeDataString(bucket)}/{EncodePath(path)}", new { expiresIn = 300 }, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStreamAsync(cancellationToken));
        var signedPath = document.RootElement.TryGetProperty("signedURL", out var legacy) ? legacy.GetString() : document.RootElement.GetProperty("signedUrl").GetString();
        if (string.IsNullOrWhiteSpace(signedPath)) throw new InvalidOperationException("Supabase did not return a signed media URL.");
        return signedPath.StartsWith("http", StringComparison.OrdinalIgnoreCase) ? signedPath : new Uri(client.BaseAddress!, signedPath.TrimStart('/')).ToString();
    }

    public async Task DeleteAsync(string bucket, string path, CancellationToken cancellationToken)
    {
        using var response = await client.DeleteAsync($"object/{Uri.EscapeDataString(bucket)}/{EncodePath(path)}", cancellationToken);
        response.EnsureSuccessStatusCode();
    }

    private static string EncodePath(string path) => string.Join('/', path.Split('/').Select(Uri.EscapeDataString));
}
