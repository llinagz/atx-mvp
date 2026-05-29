using ATX.Application.Repositories;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using Npgsql;
using PostgresErrorCodes = Npgsql.PostgresErrorCodes;

namespace ATX.Infrastructure.Persistence.Postgres;

internal sealed class PostgresGroupRepository : IGroupRepository
{
    private readonly NpgsqlDataSource dataSource;

    public PostgresGroupRepository(NpgsqlDataSource dataSource)
    {
        this.dataSource = dataSource;
    }

    public async Task<Group?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, name, description, image_url, creator_id, created_at
            from public.groups
            where id = @id
            """);
        command.Parameters.AddWithValue("id", id);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadGroup(reader) : null;
    }

    public Task<IReadOnlyCollection<Group>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return ReadGroupsAsync("""
            select g.id, g.name, g.description, g.image_url, g.creator_id, g.created_at
            from public.groups g
            inner join public.group_members gm on gm.group_id = g.id
            where gm.user_id = @userId
            order by g.name
            """, ("userId", userId), cancellationToken);
    }

    public Task<IReadOnlyCollection<Group>> GetCreatedByUserIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return ReadGroupsAsync("""
            select id, name, description, image_url, creator_id, created_at
            from public.groups
            where creator_id = @userId
            order by name
            """, ("userId", userId), cancellationToken);
    }

    public async Task AddAsync(Group group, GroupMember creatorMembership, CancellationToken cancellationToken)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

        await InsertGroupAsync(connection, group, cancellationToken);
        await InsertMemberAsync(connection, creatorMembership, cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task UpdateAsync(Group group, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            update public.groups
            set name = @name, description = @description, image_url = @imageUrl
            where id = @id
            """);
        AddGroupParameters(command, group);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid groupId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            delete from public.groups
            where id = @groupId
            """);
        command.Parameters.AddWithValue("groupId", groupId);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<GroupMember?> GetMemberAsync(Guid groupId, Guid userId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select group_id, user_id, role, total_points, joined_at
            from public.group_members
            where group_id = @groupId and user_id = @userId
            """);
        command.Parameters.AddWithValue("groupId", groupId);
        command.Parameters.AddWithValue("userId", userId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadGroupMember(reader) : null;
    }

    public async Task<IReadOnlyCollection<GroupMember>> GetMembersAsync(Guid groupId, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select group_id, user_id, role, total_points, joined_at
            from public.group_members
            where group_id = @groupId
            order by total_points desc, joined_at
            """);
        command.Parameters.AddWithValue("groupId", groupId);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var members = new List<GroupMember>();
        while (await reader.ReadAsync(cancellationToken))
        {
            members.Add(PostgresMapper.ReadGroupMember(reader));
        }

        return members;
    }

    public async Task AddMemberAsync(GroupMember member, CancellationToken cancellationToken)
    {
        try
        {
            await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
            await InsertMemberAsync(connection, member, cancellationToken);
        }
        catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new AtxException(AtxErrorKind.Conflict, "member.exists", "User is already a member of this group.");
        }
    }

    public async Task UpdateMemberAsync(GroupMember member, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            update public.group_members
            set role = @role, total_points = @totalPoints, joined_at = @joinedAt
            where group_id = @groupId and user_id = @userId
            """);
        AddMemberParameters(command, member);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task AddInviteAsync(GroupInvite invite, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            insert into public.group_invites (id, group_id, code, created_by, created_at, expires_at, is_revoked)
            values (@id, @groupId, @code, @createdBy, @createdAt, @expiresAt, @isRevoked)
            """);
        command.Parameters.AddWithValue("id", invite.Id);
        command.Parameters.AddWithValue("groupId", invite.GroupId);
        command.Parameters.AddWithValue("code", invite.Code);
        command.Parameters.AddWithValue("createdBy", invite.CreatedBy);
        command.Parameters.AddWithValue("createdAt", invite.CreatedAt);
        command.Parameters.AddWithValue("expiresAt", (object?)invite.ExpiresAt ?? DBNull.Value);
        command.Parameters.AddWithValue("isRevoked", invite.IsRevoked);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<GroupInvite?> GetInviteByCodeAsync(string code, CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand("""
            select id, group_id, code, created_by, created_at, expires_at, is_revoked
            from public.group_invites
            where upper(code) = upper(@code)
            """);
        command.Parameters.AddWithValue("code", code);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? PostgresMapper.ReadGroupInvite(reader) : null;
    }

    private async Task<IReadOnlyCollection<Group>> ReadGroupsAsync(
        string sql,
        (string Name, Guid Value) parameter,
        CancellationToken cancellationToken)
    {
        await using var command = dataSource.CreateCommand(sql);
        command.Parameters.AddWithValue(parameter.Name, parameter.Value);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);

        var groups = new List<Group>();
        while (await reader.ReadAsync(cancellationToken))
        {
            groups.Add(PostgresMapper.ReadGroup(reader));
        }

        return groups;
    }

    private static async Task InsertGroupAsync(NpgsqlConnection connection, Group group, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            insert into public.groups (id, name, description, image_url, creator_id, created_at)
            values (@id, @name, @description, @imageUrl, @creatorId, @createdAt)
            """, connection);
        AddGroupParameters(command, group);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task InsertMemberAsync(NpgsqlConnection connection, GroupMember member, CancellationToken cancellationToken)
    {
        await using var command = new NpgsqlCommand("""
            insert into public.group_members (group_id, user_id, role, total_points, joined_at)
            values (@groupId, @userId, @role, @totalPoints, @joinedAt)
            """, connection);
        AddMemberParameters(command, member);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddGroupParameters(NpgsqlCommand command, Group group)
    {
        command.Parameters.AddWithValue("id", group.Id);
        command.Parameters.AddWithValue("name", group.Name);
        command.Parameters.AddWithValue("description", (object?)group.Description ?? DBNull.Value);
        command.Parameters.AddWithValue("imageUrl", (object?)group.ImageUrl ?? DBNull.Value);
        command.Parameters.AddWithValue("creatorId", group.CreatorId);
        command.Parameters.AddWithValue("createdAt", group.CreatedAt);
    }

    private static void AddMemberParameters(NpgsqlCommand command, GroupMember member)
    {
        command.Parameters.AddWithValue("groupId", member.GroupId);
        command.Parameters.AddWithValue("userId", member.UserId);
        command.Parameters.AddWithValue("role", member.Role.ToString());
        command.Parameters.AddWithValue("totalPoints", member.TotalPoints);
        command.Parameters.AddWithValue("joinedAt", member.JoinedAt);
    }
}
