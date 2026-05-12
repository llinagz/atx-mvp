namespace ATX.Api.Auth;

public sealed class SupabaseAuthOptions
{
    public required string SupabaseUrl { get; init; }

    public required string Issuer { get; init; }

    public required string Audience { get; init; }

    public required string JwksUrl { get; init; }

    public static SupabaseAuthOptions FromConfiguration(IConfiguration configuration)
    {
        var supabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL")
            ?? configuration["Supabase:Url"]
            ?? throw new InvalidOperationException("Supabase Auth is required. Configure SUPABASE_URL for JWT validation.");

        supabaseUrl = supabaseUrl.Trim().TrimEnd('/');
        if (!Uri.TryCreate(supabaseUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttps && uri.Host is not ("localhost" or "127.0.0.1")))
        {
            throw new InvalidOperationException("SUPABASE_URL must be an absolute HTTPS URL.");
        }

        var issuer = $"{supabaseUrl}/auth/v1";
        return new SupabaseAuthOptions
        {
            SupabaseUrl = supabaseUrl,
            Issuer = issuer,
            Audience = Environment.GetEnvironmentVariable("SUPABASE_JWT_AUDIENCE")
                ?? configuration["Supabase:JwtAudience"]
                ?? "authenticated",
            JwksUrl = $"{issuer}/.well-known/jwks.json"
        };
    }
}
