using MatchData.Domain;

namespace MatchData.Tests;

public class MatchChangeStatusTests
{
    [Theory]
    [InlineData(MatchStatus.Open, MatchStatus.Locked)]
    [InlineData(MatchStatus.Open, MatchStatus.Cancelled)]
    [InlineData(MatchStatus.Locked, MatchStatus.Completed)]
    [InlineData(MatchStatus.Locked, MatchStatus.Cancelled)]
    public void ChangeStatus_AllowedTransition_UpdatesStatus(MatchStatus currentStatus, MatchStatus targetStatus)
    {
        var match = TestMatches.CreateOpen();
        match.MoveTo(currentStatus);
        
        match.ChangeStatus(targetStatus);

        Assert.Equal(targetStatus, match.Status);
    }

    [Theory]
    [InlineData(MatchStatus.Completed, MatchStatus.Open)]
    [InlineData(MatchStatus.Completed, MatchStatus.Locked)]
    [InlineData(MatchStatus.Completed, MatchStatus.Completed)]
    [InlineData(MatchStatus.Completed, MatchStatus.Cancelled)]
    [InlineData(MatchStatus.Cancelled, MatchStatus.Open)]
    [InlineData(MatchStatus.Cancelled, MatchStatus.Locked)]
    [InlineData(MatchStatus.Cancelled, MatchStatus.Completed)]
    [InlineData(MatchStatus.Cancelled, MatchStatus.Cancelled)]
    [InlineData(MatchStatus.Open, MatchStatus.Open)]
    [InlineData(MatchStatus.Open, MatchStatus.Completed)]
    [InlineData(MatchStatus.Locked, MatchStatus.Open)]
    [InlineData(MatchStatus.Locked, MatchStatus.Locked)]
    public void ChangeStatus_ForbiddenTransition_ThrowsAndKeepsStatus(MatchStatus currentStatus, MatchStatus targetStatus)
    {
        var match = TestMatches.CreateOpen();

        match.MoveTo(currentStatus);

        Assert.Throws<ConflictException>(() =>  match.ChangeStatus(targetStatus));
        Assert.Equal(currentStatus, match.Status);
    }
}
