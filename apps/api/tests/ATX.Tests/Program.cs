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
using Microsoft.Extensions.DependencyInjection;

var tests = new List<(string Name, Func<Task> Run)>
{
    ("domain keeps unresolved ties pending", DomainTieStaysPending),
    ("domain expires pending check-ins after 24h", DomainExpiration),
    ("services approve after two positive peer votes and award points once", ServiceApprovalFlow),
    ("services block duplicate votes", ServiceDuplicateVote),
    ("services block self validation", ServiceSelfVote)
};

foreach (var test in tests)
{
    await test.Run();
    Console.WriteLine($"PASS {test.Name}");
}

static Task DomainTieStaysPending()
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
        new ValidationVote { IsPositive = true },
        new ValidationVote { IsPositive = false },
        new ValidationVote { IsPositive = false }
    };

    AssertEqual(CheckInStatus.Pending, CheckInResolutionPolicy.Resolve(checkIn, votes, DateTimeOffset.UtcNow), "tie should stay pending");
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

static async Task ServiceApprovalFlow()
{
    var provider = BuildProvider();

    await using (var scope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        var updated = await checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None);
        AssertEqual(CheckInStatus.Pending, updated.Status, "one positive vote is not enough");
    }

    await using (var scope = CreateUserScope(provider, DemoIds.Marta))
    {
        var checkIns = scope.ServiceProvider.GetRequiredService<ICheckInService>();
        var updated = await checkIns.CastValidationAsync(Guid.Parse("12121212-1212-1212-1212-121212121212"), new CastValidationRequest(true), CancellationToken.None);
        AssertEqual(CheckInStatus.Approved, updated.Status, "two positive votes should approve");
    }

    await using (var scope = CreateUserScope(provider, DemoIds.Marcos))
    {
        var groups = scope.ServiceProvider.GetRequiredService<IGroupService>();
        var detail = await groups.GetGroupAsync(DemoIds.NightOwls, CancellationToken.None);
        var adrian = detail.Members.Single(member => member.UserId == DemoIds.Adrian);
        AssertEqual(1208, adrian.TotalPoints, "approved check-in should award event points exactly once");
    }
}

static async Task ServiceDuplicateVote()
{
    var provider = BuildProvider();

    await using var scope = CreateUserScope(provider, DemoIds.Marcos);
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
