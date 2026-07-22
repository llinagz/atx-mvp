using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ATX.Application.Requests;
using ATX.Application.Abstractions;
using ATX.Application.Repositories;
using ATX.Application.Services;
using ATX.Domain.Common;
using ATX.Domain.Entities;
using ATX.Domain.Enums;
using ATX.Domain.Services;
using ATX.Infrastructure;
using ATX.Infrastructure.Persistence;
using ATX.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;

var tests = new List<(string Name, Func<Task> Run)>
{
    ("auth context reads Supabase subject claim", AuthContextReadsSubjectClaim),
    ("auth context rejects invalid subject claim", AuthContextRejectsInvalidSubjectClaim),
    ("auth context limits demo header to development flag", AuthContextLimitsDemoHeaderToDevelopmentFlag),
    ("infrastructure disables unavailable GSS encryption", InfrastructureDisablesGssEncryption),
    ("missing media configuration does not block data services", MissingMediaConfigurationDoesNotBlockDataServices),
    ("domain approves when there is at least one positive vote", DomainSinglePositiveVoteApproves),
    ("domain keeps check-ins pending without positive votes", DomainZeroPositiveVotesStayPending),
    ("domain expires pending check-ins after 24h", DomainExpiration),
    ("domain opens and closes single-day events in Madrid", EventScheduleTests.DomainSingleDayEventWindow),
    ("domain keeps overnight events open into the following morning", EventScheduleTests.DomainOvernightEventWindow),
    ("domain keeps events open for up to three extra days when configured", EventScheduleTests.DomainMultiDayGraceWindow),
    ("domain applies Madrid daylight-saving offsets", EventScheduleTests.DomainEventWindowDaylightSaving),
    ("services reject invalid event date ranges", EventScheduleTests.ServiceRejectsInvalidEventDateRange),
    ("services only expose events inside their check-in window", EventScheduleTests.ServiceFiltersEventsByCheckInWindow),
    ("services reject check-ins after the event window closes", EventScheduleTests.ServiceRejectsCheckInAfterWindow),
    ("services allow members to create events in their groups", ServiceMemberCanCreateEvent),
    ("services allow an event creator to update their own event", ServiceEventCreatorCanUpdateOwnEvent),
    ("services block other members from updating another member event", ServiceMemberCannotUpdateAnotherMembersEvent),
    ("services allow administrators to delete member-created events", ServiceAdministratorCanDeleteMemberCreatedEvent),
    ("services allow an event creator to delete their own event", ServiceEventCreatorCanDeleteOwnEvent),
    ("services allow creator to delete group permanently", ServiceDeleteGroup),
    ("services delete related events and check-ins with the group", ServiceDeleteGroupRemovesRelatedData),
    ("services approve after one creator vote and award points once", ServiceCreatorApprovalFlow),
    ("services block negative validation votes", ServiceNegativeVoteDisabled),
    ("services block members from validating check-ins", ServiceMemberCannotValidateCheckIn),
    ("services block duplicate votes", ServiceDuplicateVote),
    ("services block self validation", ServiceSelfVote),
    ("services allow administrators to validate check-ins", ServiceAdministratorCanValidateCheckIn),
    ("services allow creators to validate check-ins", ServiceCreatorCanValidateCheckIn),
    ("services allow administrators to withdraw pending validations", ServiceAdministratorCanWithdrawPendingValidation),
    ("services allow creators to withdraw pending validations", ServiceCreatorCanWithdrawPendingValidation),
    ("services block members from withdrawing validations", ServiceMemberCannotWithdrawValidation),
    ("services block withdrawing a missing vote", ServiceWithdrawMissingVote),
    ("services block withdrawing from resolved check-ins", ServiceWithdrawResolvedVote),
    ("services include own check-ins in feed", ServiceFeedIncludesOwnCheckIns),
    ("services allow author to delete pending own check-in", ServiceDeleteOwnPendingCheckIn),
    ("services block deleting someone else's check-in", ServiceDeleteOtherUsersCheckIn),
    ("services block deleting resolved check-ins", ServiceDeleteResolvedCheckIn),
    ("in-memory repository removes check-ins and votes", RepositoryDeleteCheckInRemovesVotes),
    ("in-memory repository removes only the targeted vote", RepositoryRemoveVoteRemovesOnlyTargetedVote),
    ("services validate profile username", ServiceProfileRejectsShortUsername),
    ("services reject duplicate usernames", ServiceProfileRejectsDuplicateUsername),
    ("services let creator and admins adjust member points", ServiceAdminsAdjustMemberPoints),
    ("services block members from adjusting member points", ServiceNonAdminsCannotAdjustMemberPoints),
    ("services clamp adjusted member points to zero", ServiceAdjustMemberPointsClampsToZero),
    ("services let creator promote and demote administrators", ServiceCreatorUpdatesMemberRoles),
    ("services block non-creators from changing roles", ServiceNonCreatorCannotChangeRoles),
    ("services let members leave groups", ServiceMemberCanLeaveGroup),
    ("services require transfer when creator leaves", ServiceCreatorMustTransferToLeave),
    ("services block creator transfer to non-admins", ServiceCreatorCannotTransferToNonAdmin),
    ("services transfer creator and remove prior member", ServiceCreatorCanTransferAndLeave),
    ("services block last creator from leaving", ServiceCreatorCannotLeaveAsLastMember),
    ("services let creators and admins create single-use invites", ServiceAdminsCreateInvites),
    ("services block members from creating invites", ServiceMembersCannotCreateInvites),
    ("services create a profile and membership when joining", ServiceInviteCreatesProfileAndMembership),
    ("services reject a second use of an invite", ServiceInviteIsSingleUse),
    ("services reject expired and revoked invites", ServiceInactiveInvitesFail),
    ("services consume concurrent joins only once", ServiceConcurrentInviteJoin),
    ("services do not duplicate an existing membership", ServiceInviteDoesNotDuplicateMembership)
};

foreach (var test in tests)
{
    await test.Run();
    Console.WriteLine($"PASS {test.Name}");
}

static Task AuthContextReadsSubjectClaim()
{
    var context = new DefaultHttpContext();
    context.User = BuildPrincipal(DemoIds.Marta, "marta@example.com");

    var currentUser = new ClaimsCurrentUserContext(new HttpContextAccessor { HttpContext = context });

    AssertEqual(DemoIds.Marta, currentUser.UserId, "claims context should read sub as user id");
    AssertEqual("marta@example.com", currentUser.Email, "claims context should read email claim");
    return Task.CompletedTask;
}

static async Task AuthContextRejectsInvalidSubjectClaim()
{
    var context = new DefaultHttpContext();
    context.User = new ClaimsPrincipal(new ClaimsIdentity(
    [
        new Claim("sub", "not-a-uuid"),
        new Claim("email", "bad@example.com")
    ], "Bearer"));

    await AssertThrowsAsync<AtxException>(
        () =>
        {
            _ = new ClaimsCurrentUserContext(new HttpContextAccessor { HttpContext = context });
            return Task.CompletedTask;
        },
        "invalid sub claim should be rejected");
}

static async Task AuthContextLimitsDemoHeaderToDevelopmentFlag()
{
    var previousConnectionString = Environment.GetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING");
    var previousDemoFlag = Environment.GetEnvironmentVariable("ATX_ALLOW_DEMO_USER_HEADER");

    try
    {
        Environment.SetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING", "Host=localhost;Port=5432;Database=postgres;Username=test;Password=test");
        Environment.SetEnvironmentVariable("ATX_ALLOW_DEMO_USER_HEADER", "true");

        await using (var developmentProvider = BuildInfrastructureProvider("Development"))
        {
            var accessor = developmentProvider.GetRequiredService<IHttpContextAccessor>();
            accessor.HttpContext = new DefaultHttpContext();
            accessor.HttpContext.Request.Headers["X-User-Id"] = DemoIds.Carlos.ToString();

            var currentUser = developmentProvider.GetRequiredService<ICurrentUserContext>();
            AssertEqual(DemoIds.Carlos, currentUser.UserId, "demo header should work in development with flag");
        }

        await using (var productionProvider = BuildInfrastructureProvider("Production"))
        {
            var accessor = productionProvider.GetRequiredService<IHttpContextAccessor>();
            accessor.HttpContext = new DefaultHttpContext();
            accessor.HttpContext.Request.Headers["X-User-Id"] = DemoIds.Carlos.ToString();

            await AssertThrowsAsync<AtxException>(
                () =>
                {
                    _ = productionProvider.GetRequiredService<ICurrentUserContext>();
                    return Task.CompletedTask;
                },
                "demo header should not authenticate production requests");
        }
    }
    finally
    {
        Environment.SetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING", previousConnectionString);
        Environment.SetEnvironmentVariable("ATX_ALLOW_DEMO_USER_HEADER", previousDemoFlag);
    }
}

static Task InfrastructureDisablesGssEncryption()
{
    var previousConnectionString = Environment.GetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING");

    try
    {
        Environment.SetEnvironmentVariable(
            "SUPABASE_DB_CONNECTION_STRING",
            "Host=localhost;Port=5432;Database=postgres;Username=test;Password=test;SSL Mode=Require");

        using var provider = BuildInfrastructureProvider("Production");
        var dataSource = provider.GetRequiredService<NpgsqlDataSource>();
        var builder = new NpgsqlConnectionStringBuilder(dataSource.ConnectionString);

        AssertEqual(GssEncryptionMode.Disable, builder.GssEncryptionMode, "infrastructure should not probe for GSS libraries");
        AssertEqual(SslMode.Require, builder.SslMode, "disabling GSS should preserve TLS");
        return Task.CompletedTask;
    }
    finally
    {
        Environment.SetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING", previousConnectionString);
    }
}

static async Task MissingMediaConfigurationDoesNotBlockDataServices()
{
    var previousConnectionString = Environment.GetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING");
    var previousSupabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL");
    var previousServiceRoleKey = Environment.GetEnvironmentVariable("SUPABASE_SERVICE_ROLE_KEY");

    try
    {
        Environment.SetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING", "Host=localhost;Port=5432;Database=postgres;Username=test;Password=test");
        Environment.SetEnvironmentVariable("SUPABASE_URL", null);
        Environment.SetEnvironmentVariable("SUPABASE_SERVICE_ROLE_KEY", null);

        using var provider = BuildInfrastructureProvider("Production");
        var signer = provider.GetRequiredService<IMediaSigner>();

        await AssertThrowsAsync<InvalidOperationException>(
            () => signer.CreateSignedUrlAsync("avatars", "user/photo.jpg", CancellationToken.None),
            "media signing should explain missing configuration only when requested");
    }
    finally
    {
        Environment.SetEnvironmentVariable("SUPABASE_DB_CONNECTION_STRING", previousConnectionString);
        Environment.SetEnvironmentVariable("SUPABASE_URL", previousSupabaseUrl);
        Environment.SetEnvironmentVariable("SUPABASE_SERVICE_ROLE_KEY", previousServiceRoleKey);
    }
}

static Task DomainSinglePositiveVoteApproves()
{
    var checkIn = new CheckIn
    {
        Id = Guid.NewGuid(),
        Status = CheckInStatus.Pending,
        CreatedAt = DateTimeOffset.UtcNow
    };
    var votes = new[]
    {
        new ValidationVote { IsPositive = true },
        new ValidationVote { IsPositive = false },
        new ValidationVote { IsPositive = false }
    };

    AssertEqual(CheckInStatus.Approved, CheckInResolutionPolicy.Resolve(checkIn, votes, DateTimeOffset.UtcNow), "one positive vote should approve even if legacy negative votes exist");
    return Task.CompletedTask;
}

static Task DomainZeroPositiveVotesStayPending()
{
    var checkIn = new CheckIn
    {
        Id = Guid.NewGuid(),
        Status = CheckInStatus.Pending,
        CreatedAt = DateTimeOffset.UtcNow
    };
    var votes = new[]
    {
        new ValidationVote { IsPositive = false }
    };

    AssertEqual(CheckInStatus.Pending, CheckInResolutionPolicy.Resolve(checkIn, votes, DateTimeOffset.UtcNow), "check-ins without positive votes should stay pending");
    return Task.CompletedTask;
}

static Task DomainExpiration()
{
    var checkIn = new CheckIn
    {
        Id = Guid.NewGuid(),
        Status = CheckInStatus.Pending,
        CreatedAt = DateTimeOffset.UtcNow.AddHours(-25)
    };

    AssertEqual(CheckInStatus.Expired, CheckInResolutionPolicy.Resolve(checkIn, [], DateTimeOffset.UtcNow), "pending check-in should expire");
    return Task.CompletedTask;
}

static async Task ServiceCreatorApprovalFlow()
{
    var provider = BuildProvider();

    await using (var scope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        var updated = await checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None);
        AssertEqual(CheckInStatus.Approved, updated.Status, "one creator vote should approve");
    }

    await using (var scope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
        var detail = await groups.GetGroupAsync(DemoIds.NightOwls, CancellationToken.None);
        var adrian = detail.Members.Single(member => member.UserId == DemoIds.Adrian);
        AssertEqual(1208, adrian.TotalPoints, "approved check-in should award event points exactly once");
    }
}

static async Task ServiceDeleteGroup()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await groups.DeleteGroupAsync(DemoIds.Senderistas, CancellationToken.None);

    var createdGroups = await groups.GetCreatedGroupsAsync(CancellationToken.None);
    AssertEqual(false, createdGroups.Any(group => group.Id == DemoIds.Senderistas), "deleted group should not appear in created groups");
}

static async Task ServiceMemberCanCreateEvent()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var eventService = scope.ServiceProvider.GetRequiredService<IEventService>();
    var created = await eventService.CreateEventAsync(
        DemoIds.NightOwls,
        new CreateEventRequest("Noche en Malasana", "Ruta corta", null, 6, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
        CancellationToken.None);

    AssertEqual(DemoIds.Adrian, created.CreatedByUserId, "member-created event should record its creator");
    AssertEqual(true, created.IsActive, "new events should be active immediately");
}

static async Task ServiceEventCreatorCanUpdateOwnEvent()
{
    var provider = BuildProvider();
    Guid eventId;

    await using (var createScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var eventService = createScope.ServiceProvider.GetRequiredService<IEventService>();
        var created = await eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Warm-up", null, null, 5, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None);
        eventId = created.Id;
    }

    await using (var updateScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var eventService = updateScope.ServiceProvider.GetRequiredService<IEventService>();
        var updated = await eventService.UpdateEventAsync(
            eventId,
            new UpdateEventRequest("Warm-up extendido", "Con mas gente", null, 7, true, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 4), 1, new TimeOnly(6, 0)),
            CancellationToken.None);

        AssertEqual("Warm-up extendido", updated.Name, "event creator should be able to edit own event");
        AssertEqual(DemoIds.Adrian, updated.CreatedByUserId, "updating should preserve original creator");
    }
}

static async Task ServiceMemberCannotUpdateAnotherMembersEvent()
{
    var provider = BuildProvider();
    Guid eventId;

    await using (var createScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var eventService = createScope.ServiceProvider.GetRequiredService<IEventService>();
        eventId = (await eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Solo mia", null, null, 5, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None)).Id;
    }

    await using var otherMemberScope = CreateUserScope(provider, DemoIds.Marta);
    var eventServiceForOtherMember = otherMemberScope.ServiceProvider.GetRequiredService<IEventService>();

    await AssertThrowsAsync<AtxException>(
        () => eventServiceForOtherMember.UpdateEventAsync(
            eventId,
            new UpdateEventRequest("Intento ajeno", null, null, 5, true, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None),
        "other members should not update an event they did not create");
}

static async Task ServiceAdministratorCanDeleteMemberCreatedEvent()
{
    var provider = BuildProvider();
    Guid eventId;

    await using (var createScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var eventService = createScope.ServiceProvider.GetRequiredService<IEventService>();
        eventId = (await eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Para borrar", null, null, 4, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None)).Id;
    }

    await using var adminScope = CreateUserScope(provider, DemoIds.Marcos);
    var eventServiceForAdmin = adminScope.ServiceProvider.GetRequiredService<IEventService>();
    await eventServiceForAdmin.DeleteEventAsync(eventId, CancellationToken.None);

    var repository = adminScope.ServiceProvider.GetRequiredService<IEventRepository>();
    AssertEqual(null, await repository.GetByIdAsync(eventId, CancellationToken.None), "administrator should be able to delete member-created events");
}

static async Task ServiceEventCreatorCanDeleteOwnEvent()
{
    var provider = BuildProvider();
    Guid eventId;

    await using (var createScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var eventService = createScope.ServiceProvider.GetRequiredService<IEventService>();
        eventId = (await eventService.CreateEventAsync(
            DemoIds.NightOwls,
            new CreateEventRequest("Auto-delete", null, null, 4, new DateOnly(2026, 7, 3), new DateOnly(2026, 7, 3), 0, new TimeOnly(23, 59, 59)),
            CancellationToken.None)).Id;
    }

    await using var creatorScope = CreateUserScope(provider, DemoIds.Adrian);
    var eventServiceForCreator = creatorScope.ServiceProvider.GetRequiredService<IEventService>();
    await eventServiceForCreator.DeleteEventAsync(eventId, CancellationToken.None);

    var repository = creatorScope.ServiceProvider.GetRequiredService<IEventRepository>();
    AssertEqual(null, await repository.GetByIdAsync(eventId, CancellationToken.None), "event creator should be able to delete own event");
}

static async Task ServiceDeleteGroupRemovesRelatedData()
{
    var provider = BuildProvider();

    await using (var scope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.DeleteGroupAsync(DemoIds.Senderistas, CancellationToken.None);
    }

    await using (var verifyScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var events = verifyScope.ServiceProvider.GetRequiredService<IEventRepository>();
        var checkIns = verifyScope.ServiceProvider.GetRequiredService<ICheckInRepository>();

        var remainingEvents = await events.GetByGroupIdAsync(DemoIds.Senderistas, CancellationToken.None);
        var remainingCheckIns = await checkIns.GetByGroupIdsAsync([DemoIds.Senderistas], CancellationToken.None);

        AssertEqual(0, remainingEvents.Count, "deleting a group should remove its events");
        AssertEqual(0, remainingCheckIns.Count, "deleting a group should remove its check-ins");
    }
}

static async Task ServiceNegativeVoteDisabled()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(false), CancellationToken.None),
        "negative validation votes should be rejected");
}

static async Task ServiceMemberCannotValidateCheckIn()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marta);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None),
        "members should not be able to validate check-ins");
}

static async Task ServiceDuplicateVote()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
    await checkIns.CastValidationAsync(Guid.Parse("34343434-3434-3434-3434-343434343434"), new CastValidationRequest(true), CancellationToken.None);

    await AssertThrowsAsync<AtxException>(
        () => checkIns.CastValidationAsync(Guid.Parse("34343434-3434-3434-3434-343434343434"), new CastValidationRequest(true), CancellationToken.None),
        "duplicate vote should be rejected");
}

static async Task ServiceSelfVote()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None),
        "self vote should be rejected");
}

static async Task ServiceAdministratorCanValidateCheckIn()
{
    var provider = BuildProvider();

    await using (var promoteScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = promoteScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    }

    await using var scope = CreateUserScope(provider, DemoIds.Marta);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
    var voted = await checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None);

    AssertEqual(CheckInStatus.Approved, voted.Status, "administrator vote should approve the check-in");
    AssertEqual(1, voted.PositiveVotes, "administrator vote should increment positives");
    AssertEqual(true, voted.CurrentUserVote, "feed dto should expose the current positive vote");
}

static async Task ServiceCreatorCanValidateCheckIn()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
    var voted = await checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None);

    AssertEqual(CheckInStatus.Approved, voted.Status, "creator vote should approve the check-in");
    AssertEqual(1, voted.PositiveVotes, "creator vote should increment positives");
    AssertEqual(true, voted.CurrentUserVote, "feed dto should expose the current positive vote");
}

static async Task ServiceAdministratorCanWithdrawPendingValidation()
{
    var provider = BuildProvider();
    var checkInId = Guid.Parse("12121212-1212-1212-1212-121212121212");

    await using (var promoteScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = promoteScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    }

    await using (var seedScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var repository = seedScope.ServiceProvider.GetRequiredService<ICheckInRepository>();
        await repository.AddVoteAsync(new ValidationVote
        {
            Id = Guid.NewGuid(),
            CheckInId = checkInId,
            ValidatorId = DemoIds.Marta,
            IsPositive = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, CancellationToken.None);
    }

    await using (var withdrawScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var checkIns = withdrawScope.ServiceProvider.GetRequiredService<ICheckInService>();
        var updated = await checkIns.WithdrawValidationAsync(checkInId, CancellationToken.None);
        AssertEqual(CheckInStatus.Pending, updated.Status, "withdrawing a pending validation should keep the check-in pending");
        AssertEqual(0, updated.PositiveVotes, "withdrawing a pending validation should leave no positive votes");
        AssertEqual(null, updated.CurrentUserVote, "withdrawing a vote should clear the current user vote");
    }
}

static async Task ServiceCreatorCanWithdrawPendingValidation()
{
    var provider = BuildProvider();
    var checkInId = Guid.Parse("12121212-1212-1212-1212-121212121212");

    await using (var seedScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var repository = seedScope.ServiceProvider.GetRequiredService<ICheckInRepository>();
        await repository.AddVoteAsync(new ValidationVote
        {
            Id = Guid.NewGuid(),
            CheckInId = checkInId,
            ValidatorId = DemoIds.Marcos,
            IsPositive = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, CancellationToken.None);
    }

    await using (var withdrawScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var checkIns = withdrawScope.ServiceProvider.GetRequiredService<ICheckInService>();
        var updated = await checkIns.WithdrawValidationAsync(checkInId, CancellationToken.None);
        AssertEqual(CheckInStatus.Pending, updated.Status, "withdrawing a pending validation should keep the check-in pending");
        AssertEqual(0, updated.PositiveVotes, "withdrawing a pending validation should leave no positive votes");
        AssertEqual(null, updated.CurrentUserVote, "withdrawing a vote should clear the current user vote");
    }
}

static async Task ServiceMemberCannotWithdrawValidation()
{
    var provider = BuildProvider();
    var checkInId = Guid.Parse("12121212-1212-1212-1212-121212121212");

    await using (var seedScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var repository = seedScope.ServiceProvider.GetRequiredService<ICheckInRepository>();
        await repository.AddVoteAsync(new ValidationVote
        {
            Id = Guid.NewGuid(),
            CheckInId = checkInId,
            ValidatorId = DemoIds.Marta,
            IsPositive = false,
            CreatedAt = DateTimeOffset.UtcNow
        }, CancellationToken.None);
    }

    await using (var scope = CreateUserScope(provider, DemoIds.Marta))
    {
        var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        await AssertThrowsAsync<AtxException>(
            () => checkIns.WithdrawValidationAsync(checkInId, CancellationToken.None),
            "members should not be able to withdraw validations");
    }
}

static async Task ServiceWithdrawMissingVote()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.WithdrawValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), CancellationToken.None),
        "users should not be able to withdraw a vote they never cast");
}

static async Task ServiceWithdrawResolvedVote()
{
    var provider = BuildProvider();
    var checkInId = Guid.Parse("12121212-1212-1212-1212-121212121212");

    await using (var marcosScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var checkIns = marcosScope.ServiceProvider.GetRequiredService<ICheckInService>();
        await checkIns.CastValidationAsync(checkInId, new CastValidationRequest(true), CancellationToken.None);
    }

    await using (var withdrawScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var checkIns = withdrawScope.ServiceProvider.GetRequiredService<ICheckInService>();
        await AssertThrowsAsync<AtxException>(
            () => checkIns.WithdrawValidationAsync(checkInId, CancellationToken.None),
            "resolved check-ins should not allow withdrawing votes");
    }
}

static async Task ServiceFeedIncludesOwnCheckIns()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
    var feed = await checkIns.GetFeedAsync(CancellationToken.None);

    AssertEqual(true, feed.Any(item => item.Id == Guid.Parse("12121212-1212-1212-1212-121212121212")), "feed should include the current user's own check-in");
}

static async Task ServiceDeleteOwnPendingCheckIn()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await checkIns.DeleteCheckInAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), CancellationToken.None);

    var feed = await checkIns.GetFeedAsync(CancellationToken.None);
    AssertEqual(false, feed.Any(item => item.Id == Guid.Parse("12121212-1212-1212-1212-121212121212")), "deleted pending check-in should disappear from feed");
}

static async Task ServiceDeleteOtherUsersCheckIn()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.DeleteCheckInAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), CancellationToken.None),
        "users should not be able to delete someone else's check-in");
}

static async Task ServiceDeleteResolvedCheckIn()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Carlos);
    var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();

    await AssertThrowsAsync<AtxException>(
        () => checkIns.DeleteCheckInAsync(Guid.Parse("56565656-5656-5656-5656-565656565656"), CancellationToken.None),
        "resolved check-ins should not be deletable");
}

static async Task RepositoryDeleteCheckInRemovesVotes()
{
    var store = new InMemoryAtxStore();
    var repository = new InMemoryCheckInRepository(store);
    var checkInId = Guid.Parse("34343434-3434-3434-3434-343434343434");

    await repository.AddVoteAsync(new ValidationVote
    {
        Id = Guid.NewGuid(),
        CheckInId = checkInId,
        ValidatorId = DemoIds.Marcos,
        IsPositive = true,
        CreatedAt = DateTimeOffset.UtcNow
    }, CancellationToken.None);

    await repository.DeleteAsync(checkInId, CancellationToken.None);

    AssertEqual(null, await repository.GetByIdAsync(checkInId, CancellationToken.None), "deleted check-in should not exist");
    AssertEqual(0, (await repository.GetVotesAsync(checkInId, CancellationToken.None)).Count, "deleting a check-in should remove its votes in memory");
}

static async Task RepositoryRemoveVoteRemovesOnlyTargetedVote()
{
    var store = new InMemoryAtxStore();
    var repository = new InMemoryCheckInRepository(store);
    var checkInId = Guid.Parse("34343434-3434-3434-3434-343434343434");

    await repository.AddVoteAsync(new ValidationVote
    {
        Id = Guid.NewGuid(),
        CheckInId = checkInId,
        ValidatorId = DemoIds.Marcos,
        IsPositive = true,
        CreatedAt = DateTimeOffset.UtcNow
    }, CancellationToken.None);

    await repository.AddVoteAsync(new ValidationVote
    {
        Id = Guid.NewGuid(),
        CheckInId = checkInId,
        ValidatorId = DemoIds.Adrian,
        IsPositive = false,
        CreatedAt = DateTimeOffset.UtcNow
    }, CancellationToken.None);

    await repository.RemoveVoteAsync(checkInId, DemoIds.Marcos, CancellationToken.None);

    var remainingVotes = await repository.GetVotesAsync(checkInId, CancellationToken.None);
    AssertEqual(1, remainingVotes.Count, "removing one vote should keep the others");
    AssertEqual(DemoIds.Adrian, remainingVotes.Single().ValidatorId, "the untargeted vote should remain");
}

static async Task ServiceProfileRejectsShortUsername()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var profiles = scope.ServiceProvider.GetRequiredService<IProfileService>();

    await AssertThrowsAsync<AtxException>(
        () => profiles.UpsertMeAsync(new UpsertProfileRequest("ab", "Marcos", null, "Madrid"), CancellationToken.None),
        "username shorter than 3 characters should be rejected");
}

static async Task ServiceProfileRejectsDuplicateUsername()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var profiles = scope.ServiceProvider.GetRequiredService<IProfileService>();

    await AssertThrowsAsync<AtxException>(
        () => profiles.UpsertMeAsync(new UpsertProfileRequest("marta_r", "Marcos", null, "Madrid"), CancellationToken.None),
        "duplicate usernames should be rejected");
}

static async Task ServiceAdminsAdjustMemberPoints()
{
    var provider = BuildProvider();

    await using (var creatorScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = creatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        var updated = await groups.AdjustMemberPointsAsync(DemoIds.NightOwls, DemoIds.Adrian, new AdjustMemberPointsRequest(1500), CancellationToken.None);
        AssertEqual(1500, updated.TotalPoints, "creator should be able to set a member total");
    }

    await using (var promoteScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = promoteScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    }

    await using (var adminScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var groups = adminScope.ServiceProvider.GetRequiredService<IGroupService>();
        var updated = await groups.AdjustMemberPointsAsync(DemoIds.NightOwls, DemoIds.Marcos, new AdjustMemberPointsRequest(4300), CancellationToken.None);
        AssertEqual(4300, updated.TotalPoints, "administrator should be able to set the creator total");
    }
}

static async Task ServiceNonAdminsCannotAdjustMemberPoints()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await AssertThrowsAsync<AtxException>(
        () => groups.AdjustMemberPointsAsync(DemoIds.NightOwls, DemoIds.Marcos, new AdjustMemberPointsRequest(5000), CancellationToken.None),
        "members should not be able to adjust group points");
}

static async Task ServiceAdjustMemberPointsClampsToZero()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
    var updated = await groups.AdjustMemberPointsAsync(DemoIds.NightOwls, DemoIds.Adrian, new AdjustMemberPointsRequest(-20), CancellationToken.None);

    AssertEqual(0, updated.TotalPoints, "adjusted totals should not go below zero");
}

static async Task ServiceCreatorUpdatesMemberRoles()
{
    var provider = BuildProvider();

    await using var promoteScope = CreateUserScope(provider, DemoIds.Marcos);
    var groups = promoteScope.ServiceProvider.GetRequiredService<IGroupService>();
    var promoted = await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Adrian, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    AssertEqual(MemberRole.Administrator, promoted.Role, "creator should be able to promote a member to administrator");

    var demoted = await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Adrian, new UpdateMemberRoleRequest(MemberRole.Member), CancellationToken.None);
    AssertEqual(MemberRole.Member, demoted.Role, "creator should be able to demote an administrator back to member");
}

static async Task ServiceNonCreatorCannotChangeRoles()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await AssertThrowsAsync<AtxException>(
        () => groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None),
        "non-creators should not be able to update member roles");
}

static async Task ServiceMemberCanLeaveGroup()
{
    var provider = BuildProvider();

    await using (var scope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(null), CancellationToken.None);
    }

    await using (var verifyScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var groups = verifyScope.ServiceProvider.GetRequiredService<IGroupService>();
        var memberships = await groups.GetMyGroupsAsync(CancellationToken.None);
        AssertEqual(false, memberships.Any(group => group.Id == DemoIds.NightOwls), "member should no longer belong to the group after leaving");
    }
}

static async Task ServiceCreatorMustTransferToLeave()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await AssertThrowsAsync<AtxException>(
        () => groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(null), CancellationToken.None),
        "creator should need to choose an administrator before leaving");
}

static async Task ServiceCreatorCannotTransferToNonAdmin()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await AssertThrowsAsync<AtxException>(
        () => groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(DemoIds.Adrian), CancellationToken.None),
        "creator should not transfer ownership to a non-administrator");
}

static async Task ServiceCreatorCanTransferAndLeave()
{
    var provider = BuildProvider();

    await using (var promoteScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = promoteScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
        await groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(DemoIds.Marta), CancellationToken.None);
    }

    await using (var newCreatorScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var groups = newCreatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        var detail = await groups.GetGroupAsync(DemoIds.NightOwls, CancellationToken.None);
        AssertEqual(DemoIds.Marta, detail.Group.CreatorId, "selected administrator should become the new creator");
        AssertEqual(MemberRole.Creator, detail.Members.Single(member => member.UserId == DemoIds.Marta).Role, "selected administrator membership should become creator");
        AssertEqual(false, detail.Members.Any(member => member.UserId == DemoIds.Marcos), "previous creator should no longer be a member after leaving");
    }
}

static async Task ServiceCreatorCannotLeaveAsLastMember()
{
    var provider = BuildProvider();

    await using (var creatorScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = creatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    }

    await using (var adrianScope = CreateUserScope(provider, DemoIds.Adrian))
    {
        var groups = adrianScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(null), CancellationToken.None);
    }

    await using (var martaScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var groups = martaScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(null), CancellationToken.None);
    }

    await using (var creatorScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = creatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        await AssertThrowsAsync<AtxException>(
            () => groups.LeaveGroupAsync(DemoIds.NightOwls, new LeaveGroupRequest(DemoIds.Marta), CancellationToken.None),
            "creator should not be able to leave as the last remaining member");
    }
}

static async Task ServiceAdminsCreateInvites()
{
    var provider = BuildProvider();

    await using (var creatorScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = creatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        var invite = await groups.CreateInviteAsync(DemoIds.NightOwls, CancellationToken.None);
        AssertEqual(true, invite.JoinUrl.StartsWith("/join/", StringComparison.Ordinal), "creator invite should return a join URL");
        AssertEqual(true, invite.ExpiresAt <= DateTimeOffset.UtcNow.AddDays(7).AddMinutes(1), "invite should expire after seven days");
    }

    await using (var creatorScope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = creatorScope.ServiceProvider.GetRequiredService<IGroupService>();
        await groups.UpdateMemberRoleAsync(DemoIds.NightOwls, DemoIds.Marta, new UpdateMemberRoleRequest(MemberRole.Administrator), CancellationToken.None);
    }

    await using (var adminScope = CreateUserScope(provider, DemoIds.Marta))
    {
        var groups = adminScope.ServiceProvider.GetRequiredService<IGroupService>();
        var invite = await groups.CreateInviteAsync(DemoIds.NightOwls, CancellationToken.None);
        AssertEqual(true, invite.JoinUrl.StartsWith("/join/", StringComparison.Ordinal), "administrator should create invites");
    }
}

static async Task ServiceMembersCannotCreateInvites()
{
    var provider = BuildProvider();
    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();

    await AssertThrowsAsync<AtxException>(
        () => groups.CreateInviteAsync(DemoIds.NightOwls, CancellationToken.None),
        "regular members should not create invitations");
}

static async Task ServiceInviteCreatesProfileAndMembership()
{
    var provider = BuildProvider();
    var token = await CreateInviteTokenAsync(provider);
    var newUserId = Guid.NewGuid();

    await using (var joinScope = CreateUserScope(provider, newUserId))
    {
        var groups = joinScope.ServiceProvider.GetRequiredService<IGroupService>();
        var joined = await groups.JoinByInviteAsync(token, CancellationToken.None);
        AssertEqual(DemoIds.NightOwls, joined.Id, "invite should join its group");
    }

    var store = provider.GetRequiredService<InMemoryAtxStore>();
    AssertEqual(true, store.Profiles.Any(profile => profile.Id == newUserId), "join should create a default profile");
    AssertEqual(MemberRole.Member, store.Members.Single(member => member.GroupId == DemoIds.NightOwls && member.UserId == newUserId).Role, "join should add a member");
}

static async Task ServiceInviteIsSingleUse()
{
    var provider = BuildProvider();
    var token = await CreateInviteTokenAsync(provider);

    await using (var firstScope = CreateUserScope(provider, Guid.NewGuid()))
    {
        await firstScope.ServiceProvider.GetRequiredService<IGroupService>().JoinByInviteAsync(token, CancellationToken.None);
    }

    await using var secondScope = CreateUserScope(provider, Guid.NewGuid());
    await AssertThrowsAsync<AtxException>(
        () => secondScope.ServiceProvider.GetRequiredService<IGroupService>().JoinByInviteAsync(token, CancellationToken.None),
        "a consumed invite should reject another user");
}

static async Task ServiceInactiveInvitesFail()
{
    var provider = BuildProvider();
    var expiredToken = await CreateInviteTokenAsync(provider);
    var revokedToken = await CreateInviteTokenAsync(provider);
    var store = provider.GetRequiredService<InMemoryAtxStore>();
    store.Invites.Single(invite => invite.TokenHash == HashToken(expiredToken)).ExpiresAt = DateTimeOffset.UtcNow.AddMinutes(-1);
    store.Invites.Single(invite => invite.TokenHash == HashToken(revokedToken)).IsRevoked = true;

    await using var scope = CreateUserScope(provider, Guid.NewGuid());
    var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
    await AssertThrowsAsync<AtxException>(
        () => groups.JoinByInviteAsync(expiredToken, CancellationToken.None),
        "expired invite should fail");
    await AssertThrowsAsync<AtxException>(
        () => groups.JoinByInviteAsync(revokedToken, CancellationToken.None),
        "revoked invite should fail");
}

static async Task ServiceConcurrentInviteJoin()
{
    var provider = BuildProvider();
    var token = await CreateInviteTokenAsync(provider);
    var firstScope = CreateUserScope(provider, Guid.NewGuid());
    var firstGroups = firstScope.ServiceProvider.GetRequiredService<IGroupService>();
    var secondScope = CreateUserScope(provider, Guid.NewGuid());
    var secondGroups = secondScope.ServiceProvider.GetRequiredService<IGroupService>();

    var attempts = new[]
    {
        TryJoinAsync(firstGroups, token),
        TryJoinAsync(secondGroups, token)
    };
    var results = await Task.WhenAll(attempts);
    await firstScope.DisposeAsync();
    await secondScope.DisposeAsync();

    AssertEqual(1, results.Count(success => success), "only one concurrent join should succeed");
}

static async Task ServiceInviteDoesNotDuplicateMembership()
{
    var provider = BuildProvider();
    var token = await CreateInviteTokenAsync(provider);
    var store = provider.GetRequiredService<InMemoryAtxStore>();
    var before = store.Members.Count(member => member.GroupId == DemoIds.NightOwls && member.UserId == DemoIds.Adrian);

    await using var scope = CreateUserScope(provider, DemoIds.Adrian);
    await scope.ServiceProvider.GetRequiredService<IGroupService>().JoinByInviteAsync(token, CancellationToken.None);

    var after = store.Members.Count(member => member.GroupId == DemoIds.NightOwls && member.UserId == DemoIds.Adrian);
    AssertEqual(before, after, "existing membership should not be duplicated");
}

static async Task<string> CreateInviteTokenAsync(ServiceProvider provider)
{
    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
    var invite = await scope.ServiceProvider.GetRequiredService<IGroupService>().CreateInviteAsync(DemoIds.NightOwls, CancellationToken.None);
    return invite.JoinUrl["/join/".Length..];
}

static string HashToken(string token)
{
    return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token))).ToLowerInvariant();
}

static async Task<bool> TryJoinAsync(IGroupService groups, string token)
{
    try
    {
        await groups.JoinByInviteAsync(token, CancellationToken.None);
        return true;
    }
    catch (AtxException)
    {
        return false;
    }
}

static ServiceProvider BuildProvider()
{
    var services = new ServiceCollection();
    services.AddLogging();
    services.AddHttpContextAccessor();
    services.AddSingleton<IClock, SystemClock>();
    services.AddScoped<ICurrentUserContext, DemoCurrentUserContext>();
    services.AddSingleton<InMemoryAtxStore>();
    services.AddScoped<IProfileRepository, InMemoryProfileRepository>();
    services.AddScoped<IGroupRepository, InMemoryGroupRepository>();
    services.AddScoped<IEventRepository, InMemoryEventRepository>();
    services.AddScoped<ICheckInRepository, InMemoryCheckInRepository>();
    services.AddAtxServices();
    return services.BuildServiceProvider();
}

static AsyncServiceScope CreateUserScope(ServiceProvider provider, Guid userId)
{
    var accessor = provider.GetRequiredService<IHttpContextAccessor>();
    var context = new DefaultHttpContext();
    context.Request.Headers["X-User-Id"] = userId.ToString();
    accessor.HttpContext = context;
    return provider.CreateAsyncScope();
}

static ServiceProvider BuildInfrastructureProvider(string environmentName)
{
    var services = new ServiceCollection();
    services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
    services.AddSingleton<IHostEnvironment>(new TestHostEnvironment(environmentName));
    services.AddAtxInfrastructure();
    return services.BuildServiceProvider();
}

static ClaimsPrincipal BuildPrincipal(Guid userId, string email)
{
    return new ClaimsPrincipal(new ClaimsIdentity(
    [
        new Claim("sub", userId.ToString()),
        new Claim("email", email)
    ], "Bearer"));
}

static void AssertEqual<T>(T expected, T actual, string message)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
    {
        throw new InvalidOperationException($"{message}. Expected {expected}, got {actual}.");
    }
}

static async Task AssertThrowsAsync<TException>(Func<Task> action, string message)
    where TException : Exception
{
    try
    {
        await action();
    }
    catch (TException)
    {
        return;
    }

    throw new InvalidOperationException(message);
}

internal sealed class TestHostEnvironment : IHostEnvironment
{
    public TestHostEnvironment(string environmentName)
    {
        EnvironmentName = environmentName;
    }

    public string EnvironmentName { get; set; }

    public string ApplicationName { get; set; } = "ATX.Tests";

    public string ContentRootPath { get; set; } = AppContext.BaseDirectory;

    public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } =
        new Microsoft.Extensions.FileProviders.NullFileProvider();
}
