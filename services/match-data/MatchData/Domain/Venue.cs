namespace MatchData.Domain;

public class Venue
{
    public required string Name { get; set; }
    public required string Address { get; set; }
    public double Lat { get; set; }
    public double Lon { get; set; }
}