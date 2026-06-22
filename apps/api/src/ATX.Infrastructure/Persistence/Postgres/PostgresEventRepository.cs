using ATX.Application.Repositories;
using ATX.Domain.Entities;
using Npgsql;

namespace ATX.Infrastructure.Persistence.Postgres;

internal sealed class PostgresEventRepository : IEventRepository
{
    private readonly NpgsqlDataSource dataSource;

    public PostgresEventRepository(NpgsqlDataSource dataSource)
    {
        this.dataSource = dataSource;
    }

    public async Task<AtxEvent?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, group_id, created_by, name, description, image_url, points_reward, is_active,
                   start_date, end_date, check_in_close_day_offset, check_in_close_time, created_at
            from public.events
            where id = @id
            """);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadEvent(reader) : null;
    }

    public Task<IReadOnlyCollection<AtxEvent>> GetByGroupIdAsync(Guid groupId, CancellationToken cancellationToken)
    {
        return ReadEventsAsync("""
            select id, group_id, created_by, name, description, image_url, points_reward, is_active,
                   start_date, end_date, check_in_close_day_offset, check_in_close_time, created_at
            from public.events
            where group_id = @groupId
            order by start_date, name
            """, ("groupId", groupId), cancellationToken);
    }

    public async Task<IReadOnlyCollection<AtxEvent>> GetByGroupIdsAsync(IReadOnlyCollection<Guid> groupIds, CancellationToken cancellationToken)
    {
        if (groupIds.Count == 0)
        {
            return [];
        }

        await using var command = dataSource.CreateCommand("""
            select id, group_id, created_by, name, description, image_url, points_reward, is_active,
                   start_date, end_date, check_in_close_day_offset, check_in_close_time, created_at
            from public.events
            where group_id = any(@groupIds)
            order by start_date, name
            """);
        command.Parameters.AddWithValue("groupIds", groupIds.ToArray());
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await ReadEventsAsync(reader, cancellationToken);
    }

    public async Task AddAsync(AtxEvent atxEvent, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            insert into public.events (
                id, group_id, created_by, name, description, image_url, points_reward, is_active,
                start_date, end_date, check_in_close_day_offset, check_in_close_time, created_at
            )
            values (
                @id, @groupId, @createdByUserId, @name, @description, @imageUrl, @pointsReward, @isActive,
                @startDate, @endDate, @checkInCloseDayOffset, @checkInCloseTime, @createdAt
            )
            """);
        AddParameters(command, atxEvent);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(AtxEvent atxEvent, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            update public.events
            set name = @name,
                description = @description,
                image_url = @imageUrl,
                points_reward = @pointsReward,
                is_active = @isActive,
                start_date = @startDate,
                end_date = @endDate,
                check_in_close_day_offset = @checkInCloseDayOffset,
                check_in_close_time = @checkInCloseTime
            where id = @id
            """);
        AddParameters(command, atxEvent);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid eventId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("delete from public.events where id = @eventId");
        command.Parameters.AddWithValue("eventId", eventId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private async Task<IReadOnlyCollection<AtxEvent>> ReadEventsAsync(
        string sql,
        (string Name, Guid Value) parameter,
        CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await ReadEventsAsync(reader, cancellationToken);
    }

    private static async Task<IReadOnlyCollection<AtxEvent>> ReadEventsAsync(NpgsqlDataReader reader, CancellationToken cancellationToken)
    {
        var events = new List<AtxEvent>();
        while (await reader.ReadAsync(cancellationToken))
        {
            events.Add(PostgresMapper.ReadEvent(reader));
        }

        return events;
    }

    private static void AddParameters(NpgsqlCommand command, AtxEvent atxEvent)
    {
        command.Parameters.AddWithValue("id", atxEvent.Id);
        command.Parameters.AddWithValue("groupId", atxEvent.GroupId);
        command.Parameters.AddWithValue("createdByUserId", atxEvent.CreatedByUserId);
        command.Parameters.AddWithValue("name", atxEvent.Name);
        command.Parameters.AddWithValue("description", (object?)atxEvent.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("imageUrl", (object?)atxEvent.ImageUrl ?? DBNull.Value);
        command.Parameters.AddWithValue("pointsReward", atxEvent.PointsReward);
        command.Parameters.AddWithValue("isActive", atxEvent.IsActive);
        command.Parameters.AddWithValue("startDate", atxEvent.StartDate);
        command.Parameters.AddWithValue("endDate", atxEvent.EndDate);
        command.Parameters.AddWithValue("checkInCloseDayOffset", atxEvent.CheckInCloseDayOffset);
        command.Parameters.AddWithValue("checkInCloseTime", atxEvent.CheckInCloseTime);
        command.Parameters.AddWithValue("createdAt", atxEvent.CreatedAt);
    }
}
