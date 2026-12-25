using MatchData.Domain;

namespace MatchData.Tests;

public class MatchJoinTests
{
    [Fact]
    public void Join_FirstPlayer_IsConfirmed()
    {
        var match = TestMatches.CreateOpen();

        var participation = match.Join(Guid.NewGuid(), DateTimeOffset.UtcNow);

        Assert.Equal(ParticipationStatus.Confirmed, participation.Status);
    }

    [Fact]
    public void Join_WhenMatchIsFull_GoesToWaitlist()
    {
        var match = TestMatches.CreateOpen();
        for (int i = 0; i < Match.MaxPlayers; i++) 
            match.Join(Guid.NewGuid(), DateTimeOffset.UtcNow);

        var participation = match.Join(Guid.NewGuid(), DateTimeOffset.UtcNow);

        Assert.Equal(ParticipationStatus.Waitlist, participation.Status);
    }
    
    [Fact]
    public void Join_SameUserTwice_ThrowsConflict()
    {
        var match = TestMatches.CreateOpen();
        var userId = Guid.NewGuid();
        match.Join(userId, DateTimeOffset.UtcNow);

        Assert.Throws<ConflictException>(() => match.Join(userId, DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Join_WhenMatchIsNotOpen_ThrowsConflict()
    {
        var match = TestMatches.CreateOpen();
        match.ChangeStatus(MatchStatus.Locked);

        Assert.Throws<ConflictException>(() => match.Join(Guid.NewGuid(), DateTimeOffset.UtcNow));
    }
}