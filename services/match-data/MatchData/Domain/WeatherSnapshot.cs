namespace MatchData.Domain;

public class WeatherSnapshot
{
    public int? RainProbability { get; set; }
    public double? TemperatureC { get; set; }
    public double? WindKmh { get; set; }
    public required string Verdict { get; set; }
}