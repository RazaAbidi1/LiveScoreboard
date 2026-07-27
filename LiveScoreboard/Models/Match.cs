namespace LiveScoreboard.Models;

public class Match
{
    public string HomeTeam { get; }

    public string AwayTeam { get; }

    public int HomeScore { get; private set; }

    public int AwayScore { get; private set; }

    public DateTime StartedAt { get; }

    public Match(string homeTeam, string awayTeam)
    {
        HomeTeam = homeTeam;
        AwayTeam = awayTeam;

        HomeScore = 0;
        AwayScore = 0;

        StartedAt = DateTime.UtcNow;
    }

    public void UpdateScore(int homeScore, int awayScore)
    {
        HomeScore = homeScore;
        AwayScore = awayScore;
    }

    public int TotalScore => HomeScore + AwayScore;
}