using MatchData.Domain;

namespace MatchData.Tests;

public class MatchJoinTests
{
    private static Match CreateOpenMatch() =>
        new Match 
        {
            Id = Guid.NewGuid(),
            GroupId = Guid.NewGuid(),
            OrganizerId = Guid.NewGuid(),
            StartsAt = DateTimeOffset.UtcNow,
            CreatedAt = DateTimeOffset.UtcNow,
            Status = MatchStatus.Open,
            Venue = new Venue
            {
                Name = "Incredible Stadium",
                Address = "Via Manzoni, 17 (TN)"
            },
            WeatherSnapshot = new WeatherSnapshot
            {
                Verdict = "UNAVAILABLE"
            },
        };

    [Fact]
    public void Join_FirstPlayer_IsConfirmed()
    {
        var match = CreateOpenMatch();

        var participation = match.Join(Guid.NewGuid(), DateTimeOffset.Now);

        Assert.Equal(ParticipationStatus.Confirmed, participation.Status);
    }

    [Fact]
    public void Join_WhenMatchIsFull_GoesToWaitlist()
    {
        var match = CreateOpenMatch();
        for (int i = 0; i < Match.MaxPlayers; i++) 
            match.Join(Guid.NewGuid(), DateTimeOffset.Now);

        var participation = match.Join(Guid.NewGuid(), DateTimeOffset.Now);

        Assert.Equal(ParticipationStatus.Waitlist, participation.Status);
    }
    
    [Fact]
    public void Join_SameUserTwice_ThrowsConflict()
    {
        var match = CreateOpenMatch();
        var userId = Guid.NewGuid();
        match.Join(userId, DateTimeOffset.Now);

        Assert.Throws<ConflictException>(() => match.Join(userId, DateTimeOffset.Now));
    }

    [Fact]
    public void Join_WhenMatchIsNotOpen_ThrowsConflict()
    {
        var match = CreateOpenMatch();
        match.Status = MatchStatus.Locked;

        Assert.Throws<ConflictException>(() => match.Join(Guid.NewGuid(), DateTimeOffset.Now));
    }
}
