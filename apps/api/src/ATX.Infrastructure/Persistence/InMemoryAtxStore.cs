using ATX.Domain.Entities;
using ATX.Domain.Enums;

namespace ATX.Infrastructure.Persistence;

internal sealed class InMemoryAtxStore
{
    public InMemoryAtxStore()
    {
        Seed();
    }

    public object Sync { get; } = new();

    public List<Profile> Profiles { get; } = [];

    public List<Group> Groups { get; } = [];

    public List<GroupMember> Members { get; } = [];

    public List<GroupInvite> Invites { get; } = [];

    public List<AtxEvent> Events { get; } = [];

    public List<CheckIn> CheckIns { get; } = [];

    public List<ValidationVote> Votes { get; } = [];

    private void Seed()
    {
        var now = DateTimeOffset.UtcNow;
        var madridNow = TimeZoneInfo.ConvertTime(now, TimeZoneInfo.FindSystemTimeZoneById("Europe/Madrid"));
        var today = DateOnly.FromDateTime(madridNow.DateTime);

        Profiles.AddRange([
            new Profile { Id = DemoIds.Marcos, Username = "marcos_atx", FullName = "Marcos Almeria", City = "Madrid, ES", UpdatedAt = now },
            new Profile { Id = DemoIds.Adrian, Username = "adrian_g", FullName = "Adrian G.", City = "Madrid, ES", UpdatedAt = now },
            new Profile { Id = DemoIds.Marta, Username = "marta_r", FullName = "Marta R.", City = "Vigo, ES", UpdatedAt = now },
            new Profile { Id = DemoIds.Carlos, Username = "carlos_p", FullName = "Carlos P.", City = "A Coruna, ES", UpdatedAt = now }
        ]);

        Groups.AddRange([
            new Group
            {
                Id = DemoIds.NightOwls,
                Name = "Night Owls Madrid",
                Description = "Exploradores de la noche urbana, eventos exclusivos y musica electronica.",
                ImageUrl = "https://images.unsplash.com/photo-1514525253161-7a46d19cd819?auto=format&fit=crop&w=1200&q=80",
                CreatorId = DemoIds.Marcos,
                CreatedAt = now.AddDays(-45)
            },
            new Group
            {
                Id = DemoIds.Senderistas,
                Name = "Senderistas",
                Description = "Rutas, pueblos y naturaleza viva para sumar puntos fuera de casa.",
                ImageUrl = "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=1200&q=80",
                CreatorId = DemoIds.Marcos,
                CreatedAt = now.AddDays(-30)
            },
            new Group
            {
                Id = DemoIds.UrbanExplorers,
                Name = "Urban Explorers ATX",
                Description = "Parkour, fotografia nocturna y azoteas con pulso de ciudad.",
                ImageUrl = "https://images.unsplash.com/photo-1494526585095-c41746248156?auto=format&fit=crop&w=1200&q=80",
                CreatorId = DemoIds.Adrian,
                CreatedAt = now.AddDays(-20)
            }
        ]);

        Members.AddRange([
            new GroupMember { GroupId = DemoIds.NightOwls, UserId = DemoIds.Marcos, Role = MemberRole.Creator, TotalPoints = 4200, JoinedAt = now.AddDays(-45) },
            new GroupMember { GroupId = DemoIds.NightOwls, UserId = DemoIds.Adrian, Role = MemberRole.Member, TotalPoints = 1200, JoinedAt = now.AddDays(-44) },
            new GroupMember { GroupId = DemoIds.NightOwls, UserId = DemoIds.Marta, Role = MemberRole.Member, TotalPoints = 980, JoinedAt = now.AddDays(-40) },
            new GroupMember { GroupId = DemoIds.Senderistas, UserId = DemoIds.Marcos, Role = MemberRole.Creator, TotalPoints = 8250, JoinedAt = now.AddDays(-30) },
            new GroupMember { GroupId = DemoIds.Senderistas, UserId = DemoIds.Carlos, Role = MemberRole.Member, TotalPoints = 610, JoinedAt = now.AddDays(-29) },
            new GroupMember { GroupId = DemoIds.UrbanExplorers, UserId = DemoIds.Marcos, Role = MemberRole.Member, TotalPoints = 420, JoinedAt = now.AddDays(-18) },
            new GroupMember { GroupId = DemoIds.UrbanExplorers, UserId = DemoIds.Adrian, Role = MemberRole.Creator, TotalPoints = 1400, JoinedAt = now.AddDays(-20) },
            new GroupMember { GroupId = DemoIds.UrbanExplorers, UserId = DemoIds.Marta, Role = MemberRole.Member, TotalPoints = 850, JoinedAt = now.AddDays(-15) }
        ]);

        Events.AddRange([
            new AtxEvent
            {
                Id = DemoIds.FestivalOrtigueira,
                GroupId = DemoIds.NightOwls,
                CreatedByUserId = DemoIds.Marcos,
                Name = "Festival Ortigueira",
                Description = "Musica, costa y energia hasta el amanecer.",
                ImageUrl = "https://images.unsplash.com/photo-1501281668745-f7f57925c3b4?auto=format&fit=crop&w=1200&q=80",
                PointsReward = 8,
                IsActive = true,
                StartDate = today.AddDays(-2),
                EndDate = today,
                CheckInCloseDayOffset = 1,
                CheckInCloseTime = new TimeOnly(6, 0),
                CreatedAt = now.AddDays(-5)
            },
            new AtxEvent
            {
                Id = DemoIds.RutaSil,
                GroupId = DemoIds.Senderistas,
                CreatedByUserId = DemoIds.Marcos,
                Name = "Ribeira Sacra: Ruta Sil",
                Description = "Miradores, senderismo y vistas panoramicas.",
                ImageUrl = "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1200&q=80",
                PointsReward = 12,
                IsActive = true,
                StartDate = today,
                EndDate = today,
                CheckInCloseDayOffset = 0,
                CheckInCloseTime = new TimeOnly(23, 59, 59),
                CreatedAt = now.AddDays(-3)
            },
            new AtxEvent
            {
                Id = DemoIds.AzoteasChueca,
                GroupId = DemoIds.UrbanExplorers,
                CreatedByUserId = DemoIds.Adrian,
                Name = "Azoteas de Chueca",
                Description = "Sesion de fotografia nocturna en puntos exclusivos.",
                ImageUrl = "https://images.unsplash.com/photo-1519501025264-65ba15a82390?auto=format&fit=crop&w=1200&q=80",
                PointsReward = 10,
                IsActive = true,
                StartDate = today,
                EndDate = today.AddDays(1),
                CheckInCloseDayOffset = 0,
                CheckInCloseTime = new TimeOnly(23, 59, 59),
                CreatedAt = now.AddDays(-2)
            }
        ]);

        CheckIns.AddRange([
            new CheckIn
            {
                Id = Guid.Parse("12121212-1212-1212-1212-121212121212"),
                UserId = DemoIds.Adrian,
                EventId = DemoIds.FestivalOrtigueira,
                GroupId = DemoIds.NightOwls,
                ImageUrl = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1000&q=80",
                Status = CheckInStatus.Pending,
                CreatedAt = now.AddHours(-1)
            },
            new CheckIn
            {
                Id = Guid.Parse("34343434-3434-3434-3434-343434343434"),
                UserId = DemoIds.Marta,
                EventId = DemoIds.AzoteasChueca,
                GroupId = DemoIds.UrbanExplorers,
                ImageUrl = "https://images.unsplash.com/photo-1480714378408-67cf0d13bc1f?auto=format&fit=crop&w=1000&q=80",
                Status = CheckInStatus.Pending,
                CreatedAt = now.AddHours(-3)
            },
            new CheckIn
            {
                Id = Guid.Parse("56565656-5656-5656-5656-565656565656"),
                UserId = DemoIds.Carlos,
                EventId = DemoIds.RutaSil,
                GroupId = DemoIds.Senderistas,
                ImageUrl = "https://images.unsplash.com/photo-1500534314209-a25ddb2bd429?auto=format&fit=crop&w=1000&q=80",
                Status = CheckInStatus.Approved,
                CreatedAt = now.AddHours(-8),
                ResolvedAt = now.AddHours(-6),
                PointsAwarded = true
            }
        ]);
    }
}
