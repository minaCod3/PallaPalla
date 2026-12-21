namespace MatchData.Domain;

public class Participation
{
    public Guid UserId { get; set; }
    public Guid MatchId { get; set; }
    public ParticipationStatus Status { get; set; }
    public DateTimeOffset JoinedAt { get; set; }
}