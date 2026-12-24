using MatchData.Domain;

namespace MatchData.Tests;

public class MatchLeaveTests
{
    private static (Match Match, List<Guid> UserIds) CreateFullMatchWithWaitlist(int waitlistCount)
    {
        var match =  new Match 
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

        var t0 = new DateTimeOffset(2027, 1, 1, 18, 0, 0, TimeSpan.Zero);
        var userIds = new List<Guid>();

        for (int i = 0; i < Match.MaxPlayers + waitlistCount; i++)
        {
            var userId = Guid.NewGuid();
            userIds.Add(userId);
            match.Join(userId, t0.AddMinutes(i));
        }
        
        return (match, userIds);
    }      
         
    [Fact]
    public void Leave_ConfirmedWithWaitlist_PromotesFirstInWaitlist()
    {
        var (match, userIds) = CreateFullMatchWithWaitlist(2);
        var firstInWaitlist = userIds[Match.MaxPlayers];

        var promoted = match.Leave(userIds[0]);

        Assert.Equal(firstInWaitlist, promoted);
        Assert.Equal(
            ParticipationStatus.Confirmed, 
            match.Participations.Single(p => p.UserId == firstInWaitlist).Status
        );
    }

    [Fact]
    public void Leave_ConfirmedWithEmptyWaitlist_ReturnsNull()
    {
        var (match, userIds) = CreateFullMatchWithWaitlist(0);

        var promoted = match.Leave(userIds[0]);

        Assert.Null(promoted);
    }        

    [Fact]
    public void Leave_WaitlistedPlayer_PromotesNobody()
    {
        var (match, userIds) = CreateFullMatchWithWaitlist(2);
        var secondInWaitlist = userIds[Match.MaxPlayers + 1];

        var promoted = match.Leave(userIds[Match.MaxPlayers]);

        Assert.Null(promoted);
        Assert.Equal(
            ParticipationStatus.Waitlist, 
            match.Participations.Single(p => p.UserId == secondInWaitlist).Status
        );
    }

    [Fact]
    public void Leave_UserNotInList_ThrowsNotFound()
    {
        var (match, _) = CreateFullMatchWithWaitlist(0);

        Assert.Throws<NotFoundException>(() => match.Leave(Guid.NewGuid()));
    }

    [Theory]
    [InlineData(MatchStatus.Locked)]
    [InlineData(MatchStatus.Completed)]
    [InlineData(MatchStatus.Cancelled)]
    public void Leave_WhenMatchIsNotOpen_ThrowsConflict(MatchStatus status)
    {
        var (match, userIds) = CreateFullMatchWithWaitlist(0);
        match.Status = status;

        Assert.Throws<ConflictException>(() => match.Leave(userIds[0]));
    }
}
