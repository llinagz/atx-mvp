using ATX.Domain.Entities;
using ATX.Domain.Enums;
using Npgsql;

namespace ATX.Infrastructure.Persistence.Postgres;

internal static class PostgresMapper
{
    public static Profile ReadProfile(NpgsqlDataReader reader)
    {
        return new Profile
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            Username = reader.GetString(reader.GetOrdinal("username")),
            FullName = ReadNullableString(reader, "full_name"),
            AvatarUrl = ReadNullableString(reader, "avatar_url"),
            City = ReadNullableString(reader, "city"),
            UpdatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("updated_at"))
        };
    }

    public static Group ReadGroup(NpgsqlDataReader reader)
    {
        return new Group
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Description = ReadNullableString(reader, "description"),
            ImageUrl = ReadNullableString(reader, "image_url"),
            CreatorId = reader.GetGuid(reader.GetOrdinal("creator_id")),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at"))
        };
    }

    public static GroupMember ReadGroupMember(NpgsqlDataReader reader)
    {
        return new GroupMember
        {
            GroupId = reader.GetGuid(reader.GetOrdinal("group_id")),
            UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
            Role = Enum.Parse<MemberRole>(reader.GetString(reader.GetOrdinal("role"))),
            TotalPoints = reader.GetInt32(reader.GetOrdinal("total_points")),
            JoinedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("joined_at"))
        };
    }

    public static GroupInvite ReadGroupInvite(NpgsqlDataReader reader)
    {
        var expiresAtOrdinal = reader.GetOrdinal("expires_at");
        var consumedAtOrdinal = reader.GetOrdinal("consumed_at");
        var consumedByOrdinal = reader.GetOrdinal("consumed_by");
        return new GroupInvite
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            GroupId = reader.GetGuid(reader.GetOrdinal("group_id")),
            TokenHash = reader.GetString(reader.GetOrdinal("token_hash")),
            CreatedBy = reader.GetGuid(reader.GetOrdinal("created_by")),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at")),
            ExpiresAt = reader.IsDBNull(expiresAtOrdinal) ? null : reader.GetFieldValue<DateTimeOffset>(expiresAtOrdinal),
            IsRevoked = reader.GetBoolean(reader.GetOrdinal("is_revoked")),
            ConsumedAt = reader.IsDBNull(consumedAtOrdinal) ? null : reader.GetFieldValue<DateTimeOffset>(consumedAtOrdinal),
            ConsumedBy = reader.IsDBNull(consumedByOrdinal) ? null : reader.GetGuid(consumedByOrdinal)
        };
    }

    public static AtxEvent ReadEvent(NpgsqlDataReader reader)
    {
        return new AtxEvent
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            GroupId = reader.GetGuid(reader.GetOrdinal("group_id")),
            CreatedByUserId = reader.GetGuid(reader.GetOrdinal("created_by")),
            Name = reader.GetString(reader.GetOrdinal("name")),
            Description = ReadNullableString(reader, "description"),
            ImageUrl = ReadNullableString(reader, "image_url"),
            PointsReward = reader.GetInt32(reader.GetOrdinal("points_reward")),
            IsActive = reader.GetBoolean(reader.GetOrdinal("is_active")),
            StartDate = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("start_date")),
            EndDate = reader.GetFieldValue<DateOnly>(reader.GetOrdinal("end_date")),
            CheckInCloseDayOffset = reader.GetInt16(reader.GetOrdinal("check_in_close_day_offset")),
            CheckInCloseTime = reader.GetFieldValue<TimeOnly>(reader.GetOrdinal("check_in_close_time")),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at"))
        };
    }

    public static CheckIn ReadCheckIn(NpgsqlDataReader reader)
    {
        var resolvedAtOrdinal = reader.GetOrdinal("resolved_at");
        return new CheckIn
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            UserId = reader.GetGuid(reader.GetOrdinal("user_id")),
            EventId = reader.GetGuid(reader.GetOrdinal("event_id")),
            GroupId = reader.GetGuid(reader.GetOrdinal("group_id")),
            ImageUrl = reader.GetString(reader.GetOrdinal("image_url")),
            Status = Enum.Parse<CheckInStatus>(reader.GetString(reader.GetOrdinal("status"))),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at")),
            ResolvedAt = reader.IsDBNull(resolvedAtOrdinal) ? null : reader.GetFieldValue<DateTimeOffset>(resolvedAtOrdinal),
            PointsAwarded = reader.GetBoolean(reader.GetOrdinal("points_awarded"))
        };
    }

    public static ValidationVote ReadVote(NpgsqlDataReader reader)
    {
        return new ValidationVote
        {
            Id = reader.GetGuid(reader.GetOrdinal("id")),
            CheckInId = reader.GetGuid(reader.GetOrdinal("check_in_id")),
            ValidatorId = reader.GetGuid(reader.GetOrdinal("validator_id")),
            IsPositive = reader.GetBoolean(reader.GetOrdinal("is_positive")),
            CreatedAt = reader.GetFieldValue<DateTimeOffset>(reader.GetOrdinal("created_at"))
        };
    }

    private static string? ReadNullableString(NpgsqlDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }
}
