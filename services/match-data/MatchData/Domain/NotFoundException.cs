namespace MatchData.Domain;

public class NotFoundException(string message) : Exception(message);