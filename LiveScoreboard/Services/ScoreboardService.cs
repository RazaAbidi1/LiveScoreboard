using LiveScoreboard.Interfaces;
using LiveScoreboard.Models;

namespace LiveScoreboard.Services;

public class ScoreboardService : IScoreboard
{
    private readonly List<Match> _matches = new();

    public void StartMatch(string homeTeam, string awayTeam)
    {
        // Validate team names
        if (string.IsNullOrWhiteSpace(homeTeam))
            throw new ArgumentException("Home team cannot be empty.", nameof(homeTeam));

        if (string.IsNullOrWhiteSpace(awayTeam))
            throw new ArgumentException("Away team cannot be empty.", nameof(awayTeam));

        // A team cannot play itself
        if (homeTeam.Equals(awayTeam, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("A team cannot play against itself.");

        // A team cannot already be playing
        bool teamAlreadyPlaying = _matches.Any(m =>
            m.HomeTeam.Equals(homeTeam, StringComparison.OrdinalIgnoreCase) ||
            m.AwayTeam.Equals(homeTeam, StringComparison.OrdinalIgnoreCase) ||
            m.HomeTeam.Equals(awayTeam, StringComparison.OrdinalIgnoreCase) ||
            m.AwayTeam.Equals(awayTeam, StringComparison.OrdinalIgnoreCase));

        if (teamAlreadyPlaying)
            throw new InvalidOperationException("One or both teams are already playing another match.");

        _matches.Add(new Match(homeTeam, awayTeam));
    }

    public void UpdateScore(
    string homeTeam,
    string awayTeam,
    int homeScore,
    int awayScore)
{
    // Scores cannot be negative
    if (homeScore < 0 || awayScore < 0)
        throw new ArgumentException("Scores cannot be negative.");

    // Find the match
    var match = FindMatch(homeTeam, awayTeam);

    // Match not found
    if (match is null)
        throw new InvalidOperationException("Match not found.");

    // Update the score
    match.UpdateScore(homeScore, awayScore);
}

    public void FinishMatch(
        string homeTeam,
        string awayTeam)
    {
        // Find the match
    var match = FindMatch(homeTeam, awayTeam);

    // Match not found
    if (match is null)
        throw new InvalidOperationException("Match not found.");

    // Remove the match
    _matches.Remove(match);
    }

    public IReadOnlyCollection<Match> GetSummary()
    {
         return _matches
        .OrderByDescending(match => match.TotalScore)
        .ThenByDescending(match => match.StartedAt)
        .ToList();
    }

    public Match? GetHighestScoringMatch()
    {
           return _matches
        .OrderByDescending(match => match.TotalScore)
        .ThenByDescending(match => match.StartedAt)
        .FirstOrDefault();
    }
    private Match? FindMatch(string homeTeam, string awayTeam)
{
    return _matches.FirstOrDefault(m =>
        m.HomeTeam.Equals(homeTeam, StringComparison.OrdinalIgnoreCase) &&
        m.AwayTeam.Equals(awayTeam, StringComparison.OrdinalIgnoreCase));
}
    
}