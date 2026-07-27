using LiveScoreboard.Models;

namespace LiveScoreboard.Interfaces;

public interface IScoreboard
{
    void StartMatch(string homeTeam, string awayTeam);

    void UpdateScore(
        string homeTeam,
        string awayTeam,
        int homeScore,
        int awayScore);

    void FinishMatch(
        string homeTeam,
        string awayTeam);

    IReadOnlyCollection<Match> GetSummary();

    Match? GetHighestScoringMatch();
}