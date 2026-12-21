namespace MatchData.Domain;

public class Match
{
    public const int MaxPlayers = 10;

    public Guid Id { get; set; }
    public Guid GroupId { get; set; }
    public Guid OrganizerId { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public required Venue Venue { get; set; }
    public required WeatherSnapshot WeatherSnapshot { get; set; }
    public decimal PitchCost { get; set; }
    public MatchStatus Status { get; set; }
    public List<Participation> Participations { get; set; } = [];
}