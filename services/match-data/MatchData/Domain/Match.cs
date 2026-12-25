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
    public MatchStatus Status { get; private set; }
    public List<Participation> Participations { get; set; } = [];

    public Participation Join(Guid userId, DateTimeOffset now)
    {
        if (Status != MatchStatus.Open) throw new ConflictException("Sign-ups for this match are closed");
        if (Participations.Any(p => p.UserId == userId)) throw new ConflictException("This user has already joined the match");
        
        bool canBeConfirmed = Participations.Count(p => p.Status == ParticipationStatus.Confirmed) < MaxPlayers;
        var status = canBeConfirmed ? ParticipationStatus.Confirmed : ParticipationStatus.Waitlist;

        var p = new Participation
        {
            UserId = userId,
            MatchId = Id,
            Status = status,
            JoinedAt = now
        };

        Participations.Add(p);
        return p;
    }

    public Guid? Leave(Guid userId)
    {
        if (Status != MatchStatus.Open) throw new ConflictException("The participant list of this match can no longer be changed");
        var participation = Participations.FirstOrDefault(p => p.UserId == userId);
        if (participation is null) throw new NotFoundException("Participant not found");

        Participations.Remove(participation);

        var wasConfirmed = participation.Status == ParticipationStatus.Confirmed;
        if (!wasConfirmed) return null;
        
        var firstInQueue = Participations
            .Where(p => p.Status == ParticipationStatus.Waitlist)
            .OrderBy(p => p.JoinedAt)
            .FirstOrDefault();

        if (firstInQueue is null) return null;

        firstInQueue.Status = ParticipationStatus.Confirmed;
        return firstInQueue.UserId;
    }

    public void ChangeStatus(MatchStatus newStatus)
    {
        if (!Status.CanTransitionTo(newStatus))
            throw new ConflictException($"Cannot change match status from {Status} to {newStatus}");

        Status = newStatus;
    }
}