using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using Npgsql;
using PostgresErrorCodes = Npgsql.PostgresErrorCodes;

namespace ATX.Infrastructure.Persistence.Postgres;

internal sealed class PostgresProfileRepository : IProfileRepository
{
    private readonly NpgsqlDataSource dataSource;

    public PostgresProfileRepository(NpgsqlDataSource dataSource)
    {
        this.dataSource = dataSource;
    }

    public async Task<Profile?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        const string sql = """
            select id, username, full_name, avatar_url, city, updated_at
            from public.profiles
            where id = @id
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadProfile(reader) : null;
    }

    public async Task<IReadOnlyCollection<Profile>> GetByIdsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        const string sql = """
            select id, username, full_name, avatar_url, city, updated_at
            from public.profiles
            where id = any(@ids)
            """;

        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue("ids", ids.ToArray());
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var profiles = new List<Profile>();
        while (await reader.ReadAsync(cancellationToken))
        {
            profiles.Add(PostgresMapper.ReadProfile(reader));
        }

        return profiles;
    }

    public async Task UpsertAsync(Profile profile, CancellationToken cancellationToken)
    {
        try
        {
            const string sql = """
                insert into public.profiles (id, username, full_name, avatar_url, city, updated_at)
                values (@id, @username, @fullName, @avatarUrl, @city, @updatedAt)
                on conflict (id) do update set
                    username = excluded.username,
                    full_name = excluded.full_name,
                    avatar_url = excluded.avatar_url,
                    city = excluded.city,
                    updated_at = excluded.updated_at
                """;

            await using var command = dataSource.CreateCommand(sql);
            command.Parameters.AddWithValue("id", profile.Id);
            command.Parameters.AddWithValue("username", profile.Username);
            command.Parameters.AddWithValue("fullName", (object?)profile.FullName ?? DBNull.Value);
            command.Parameters.AddWithValue("avatarUrl", (object?)profile.AvatarUrl ?? DBNull.Value);
            command.Parameters.AddWithValue("city", (object?)profile.City ?? DBNull.Value);
            command.Parameters.AddWithValue("updatedAt", profile.UpdatedAt);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new AtxException(AtxErrorKind.Conflict, "profile.username_taken", "This username is already in use.");
        }
    }
}
