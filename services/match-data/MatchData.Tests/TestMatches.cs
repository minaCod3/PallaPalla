using MatchData.Domain;

namespace MatchData.Tests;

internal static class TestMatches
{
    public static Match CreateOpen() => 
        new Match 
            {
                Id = Guid.NewGuid(),
                GroupId = Guid.NewGuid(),
                OrganizerId = Guid.NewGuid(),
                StartsAt = DateTimeOffset.UtcNow,
                CreatedAt = DateTimeOffset.UtcNow,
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

    public static Match MoveTo(this Match match, MatchStatus target)
    {
        if (match.Status == target) return match;
        if (target == MatchStatus.Completed) match.ChangeStatus(MatchStatus.Locked);
        match.ChangeStatus(target);

        return match;
    }

}
