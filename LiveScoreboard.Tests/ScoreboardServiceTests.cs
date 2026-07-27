using LiveScoreboard.Services;
using Xunit;

namespace LiveScoreboard.Tests;

public class ScoreboardServiceTests
{
    [Fact]
    public void StartMatch_ShouldAddNewMatch()
    {
        // Arrange
        var scoreboard = new ScoreboardService();

        // Act
        scoreboard.StartMatch("Spain", "Brazil");

        // Assert
        var summary = scoreboard.GetSummary();

        Assert.Single(summary);

        var match = summary.First();

        Assert.Equal("Spain", match.HomeTeam);
        Assert.Equal("Brazil", match.AwayTeam);
        Assert.Equal(0, match.HomeScore);
        Assert.Equal(0, match.AwayScore);
    }
    [Fact]
public void StartMatch_WithEmptyHomeTeam_ShouldThrowException()
{
    var scoreboard = new ScoreboardService();

    Assert.Throws<ArgumentException>(() =>
        scoreboard.StartMatch("", "Brazil"));
}
[Fact]
public void StartMatch_WithEmptyAwayTeam_ShouldThrowException()
{
    var scoreboard = new ScoreboardService();

    Assert.Throws<ArgumentException>(() =>
        scoreboard.StartMatch("Spain", ""));
}
[Fact]
public void StartMatch_WithSameTeams_ShouldThrowException()
{
    var scoreboard = new ScoreboardService();

    Assert.Throws<ArgumentException>(() =>
        scoreboard.StartMatch("Spain", "Spain"));
}
[Fact]
public void StartMatch_WhenTeamAlreadyPlaying_ShouldThrowException()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Spain", "Brazil");

    Assert.Throws<InvalidOperationException>(() =>
        scoreboard.StartMatch("Spain", "Italy"));
}
[Fact]
public void UpdateScore_ShouldUpdateMatchScore()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Spain", "Brazil");

    scoreboard.UpdateScore("Spain", "Brazil", 2, 1);

    var match = scoreboard.GetSummary().First();

    Assert.Equal(2, match.HomeScore);
    Assert.Equal(1, match.AwayScore);
}
[Fact]
public void UpdateScore_WithNegativeScore_ShouldThrowException()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Spain", "Brazil");

    Assert.Throws<ArgumentException>(() =>
        scoreboard.UpdateScore("Spain", "Brazil", -1, 2));
}
[Fact]
public void FinishMatch_ShouldRemoveMatch()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Spain", "Brazil");

    scoreboard.FinishMatch("Spain", "Brazil");

    Assert.Empty(scoreboard.GetSummary());
}
[Fact]
public void GetHighestScoringMatch_ShouldReturnCorrectMatch()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Spain", "Brazil");
    scoreboard.UpdateScore("Spain", "Brazil", 10, 2);

    scoreboard.StartMatch("Mexico", "Canada");
    scoreboard.UpdateScore("Mexico", "Canada", 0, 5);

    var match = scoreboard.GetHighestScoringMatch();

    Assert.NotNull(match);
    Assert.Equal("Spain", match!.HomeTeam);
}
[Fact]
public void GetSummary_ShouldReturnMatchesInCorrectOrder()
{
    var scoreboard = new ScoreboardService();

    scoreboard.StartMatch("Mexico", "Canada");
    scoreboard.UpdateScore("Mexico", "Canada", 0, 5);

    scoreboard.StartMatch("Spain", "Brazil");
    scoreboard.UpdateScore("Spain", "Brazil", 10, 2);

    scoreboard.StartMatch("Germany", "France");
    scoreboard.UpdateScore("Germany", "France", 2, 2);

    scoreboard.StartMatch("Uruguay", "Italy");
    scoreboard.UpdateScore("Uruguay", "Italy", 6, 6);

    scoreboard.StartMatch("Argentina", "Australia");
    scoreboard.UpdateScore("Argentina", "Australia", 3, 1);

    var summary = scoreboard.GetSummary().ToList();

    Assert.Equal("Uruguay", summary[0].HomeTeam);
    Assert.Equal("Spain", summary[1].HomeTeam);
    Assert.Equal("Mexico", summary[2].HomeTeam);
    Assert.Equal("Argentina", summary[3].HomeTeam);
    Assert.Equal("Germany", summary[4].HomeTeam);
}
}