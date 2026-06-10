using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using ATX.Domain.Enums;
using Npgsql;
using PostgresErrorCodes = Npgsql.PostgresErrorCodes;

namespace ATX.Infrastructure.Persistence.Postgres;

internal sealed class PostgresCheckInRepository : ICheckInRepository
{
    private readonly NpgsqlDataSource dataSource;

    public PostgresCheckInRepository(NpgsqlDataSource dataSource)
    {
        this.dataSource = dataSource;
    }

    public async Task<CheckIn?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, user_id, event_id, group_id, image_url, status, created_at, resolved_at, points_awarded
            from public.check_ins
            where id = @id
            """);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadCheckIn(reader) : null;
    }

    public async Task<IReadOnlyCollection<CheckIn>> GetByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken)
    {
        if (groupIds.Count == 0)
        {
            return [];
        }

        await using var command = dataSource.CreateCommand("""
            select id, user_id, event_id, group_id, image_url, status, created_at, resolved_at, points_awarded
            from public.check_ins
            where group_id = any(@groupIds)
            order by created_at desc
            """);
        command.Parameters.AddWithValue("groupIds", groupIds.ToArray());
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await ReadCheckInsAsync(reader, cancellationToken);
    }

    public async Task<IReadOnlyCollection<CheckIn>> GetByStatusAsync(CheckInStatus status, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, user_id, event_id, group_id, image_url, status, created_at, resolved_at, points_awarded
            from public.check_ins
            where status = @status
            order by created_at
            """);
        command.Parameters.AddWithValue("status", status.ToString());
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await ReadCheckInsAsync(reader, cancellationToken);
    }

    public async Task AddAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            insert into public.check_ins (id, user_id, event_id, group_id, image_url, status, created_at, resolved_at, points_awarded)
            values (@id, @userId, @eventId, @groupId, @imageUrl, @status, @createdAt, @resolvedAt, @pointsAwarded)
            """);
        AddCheckInParameters(command, checkIn);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(CheckIn checkIn, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            update public.check_ins
            set status = @status,
                resolved_at = @resolvedAt,
                points_awarded = @pointsAwarded,
                image_url = @imageUrl
            where id = @id
            """);
        AddCheckInParameters(command, checkIn);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            delete from public.check_ins
            where id = @checkInId
            """);
        command.Parameters.AddWithValue("checkInId", checkInId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<ValidationVote>> GetVotesAsync(Guid checkInId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, check_in_id, validator_id, is_positive, created_at
            from public.validations
            where check_in_id = @checkInId
            order by created_at
            """);
        command.Parameters.AddWithValue("checkInId", checkInId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var votes = new List<ValidationVote>();
        while (await reader.ReadAsync(cancellationToken))
        {
            votes.Add(PostgresMapper.ReadVote(reader));
        }

        return votes;
    }

    public async Task<ValidationVote?> GetVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, check_in_id, validator_id, is_positive, created_at
            from public.validations
            where check_in_id = @checkInId and validator_id = @validatorId
            """);
        command.Parameters.AddWithValue("checkInId", checkInId);
        command.Parameters.AddWithValue("validatorId", validatorId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadVote(reader) : null;
    }

    public async Task AddVoteAsync(ValidationVote vote, CancellationToken cancellationToken)
    {
        try
        {
            await using var command = dataSource.CreateCommand("""
                insert into public.validations (id, check_in_id, validator_id, is_positive, created_at)
                values (@id, @checkInId, @validatorId, @isPositive, @createdAt)
                """);
            command.Parameters.AddWithValue("id", vote.Id);
            command.Parameters.AddWithValue("checkInId", vote.CheckInId);
            command.Parameters.AddWithValue("validatorId", vote.ValidatorId);
            command.Parameters.AddWithValue("isPositive", vote.IsPositive);
            command.Parameters.AddWithValue("createdAt", vote.CreatedAt);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new AtxException(AtxErrorKind.Conflict, "checkin.duplicate_vote", "You have already voted on this check-in.");
        }
    }

    public async Task RemoveVoteAsync(Guid checkInId, Guid validatorId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            delete from public.validations
            where check_in_id = @checkInId and validator_id = @validatorId
            """);
        command.Parameters.AddWithValue("checkInId", checkInId);
        command.Parameters.AddWithValue("validatorId", validatorId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<IReadOnlyCollection<CheckIn>> ReadCheckInsAsync(
        NpgsqlDataReader reader,
        CancellationToken cancellationToken)
    {
        var checkIns = new List<CheckIn>();
        while (await reader.ReadAsync(cancellationToken))
        {
            checkIns.Add(PostgresMapper.ReadCheckIn(reader));
        }

        return checkIns;
    }

    private static void AddCheckInParameters(NpgsqlCommand command, CheckIn checkIn)
    {
        command.Parameters.AddWithValue("id", checkIn.Id);
        command.Parameters.AddWithValue("userId", checkIn.UserId);
        command.Parameters.AddWithValue("eventId", checkIn.EventId);
        command.Parameters.AddWithValue("groupId", checkIn.GroupId);
        command.Parameters.AddWithValue("imageUrl", checkIn.ImageUrl);
        command.Parameters.AddWithValue("status", checkIn.Status.ToString());
        command.Parameters.AddWithValue("createdAt", checkIn.CreatedAt);
        command.Parameters.AddWithValue("resolvedAt", (object?)checkIn.ResolvedAt ?? DBNull.Value);
        command.Parameters.AddWithValue("pointsAwarded", checkIn.PointsAwarded);
    }
}
