using MatchData.Domain;

namespace MatchData.Tests;

public class MatchStatusTransitionTests 
{

    [Theory]
    [InlineData(MatchStatus.Open, MatchStatus.Locked)]
    [InlineData(MatchStatus.Open, MatchStatus.Cancelled)]
    [InlineData(MatchStatus.Locked, MatchStatus.Completed)]
    [InlineData(MatchStatus.Locked, MatchStatus.Cancelled)]
    public void ShouldAcceptTransition(MatchStatus from, MatchStatus to)
    {
        Assert.True(from.CanTransitionTo(to));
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
    public void ShouldRefuseTransition(MatchStatus from, MatchStatus to)
    {
        Assert.False(from.CanTransitionTo(to));
    }
}
