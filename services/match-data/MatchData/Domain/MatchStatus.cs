namespace MatchData.Domain;

public enum MatchStatus
{
    Open,
    Locked,
    Completed,
    Cancelled
}

public static class MatchStatusExtensions
{
    public static bool CanTransitionTo(this MatchStatus currentStatus, MatchStatus nextStatus) =>
        (currentStatus, nextStatus) switch
        {
            (MatchStatus.Open, MatchStatus.Locked) => true,
            (MatchStatus.Locked, MatchStatus.Completed) => true,
            (MatchStatus.Open, MatchStatus.Cancelled) => true,
            (MatchStatus.Locked, MatchStatus.Cancelled) => true,
            (_) => false
        };
}