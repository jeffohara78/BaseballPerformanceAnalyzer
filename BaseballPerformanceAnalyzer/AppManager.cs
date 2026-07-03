using BaseballPerformanceAnalyzer.Models;
using BaseballPerformanceAnalyzer.Services;
using BaseballPerformanceAnalyzer.Utilities;

namespace BaseballPerformanceAnalyzer;

public class AppManager
{
    private readonly PlayerStatManager _manager;
    private readonly BaseballStatCalculator _calculator;

    public AppManager()
    {
        _manager = new PlayerStatManager();
        _calculator = new BaseballStatCalculator();
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            ConsoleHelper.PrintHeader("Baseball Performance Analyzer");

            Console.WriteLine("This app helps analyze baseball hitting performance using common statistics.");
            Console.WriteLine("It calculates batting average, on-base percentage, slugging, OPS,");
            Console.WriteLine("total bases, singles, and a performance grade.");
            Console.WriteLine();

            Console.WriteLine("Main Menu");
            Console.WriteLine("----------------------------------------------");
            Console.WriteLine("1. Add Player Game Stat Line");
            Console.WriteLine("2. View All Stat Lines");
            Console.WriteLine("3. View Detailed Player Analysis");
            Console.WriteLine("4. Search Player Stat Lines");
            Console.WriteLine("5. Exit");
            Console.WriteLine();

            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddPlayerStatLine();
                    break;
                case "2":
                    ViewAllStatLines();
                    break;
                case "3":
                    ViewDetailedAnalysis();
                    break;
                case "4":
                    SearchPlayerStats();
                    break;
                case "5":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option.");
                    ConsoleHelper.Pause();
                    break;
            }
        }
    }

    private void AddPlayerStatLine()
    {
        ConsoleHelper.PrintHeader("Add Player Game Stat Line");

        Console.WriteLine("Enter one player's offensive stat line from a baseball game.");
        Console.WriteLine();
        Console.WriteLine("Example:");
        Console.WriteLine("Player: Rafael Devers");
        Console.WriteLine("At-bats: 4");
        Console.WriteLine("Hits: 2");
        Console.WriteLine("Doubles: 1");
        Console.WriteLine("Home runs: 1");
        Console.WriteLine();
        Console.WriteLine("Enter 0 for the player name to return to the main menu.");
        Console.WriteLine();

        string playerName = InputHelper.AskText(
            "Player name",
            "Example: Rafael Devers");

        if (playerName == "0") return;

        string teamName = InputHelper.AskText(
            "Team name",
            "Example: Boston Red Sox");

        string opponent = InputHelper.AskText(
            "Opponent",
            "Example: New York Yankees");

        int atBats = InputHelper.AskNonNegativeNumber(
            "At-bats",
            "Official batting attempts. Walks do not count as at-bats.");

        int hits = InputHelper.AskNonNegativeNumber(
            "Hits",
            "Total hits, including singles, doubles, triples, and home runs.");

        int doubles = InputHelper.AskNonNegativeNumber(
            "Doubles",
            "How many of the hits were doubles?");

        int triples = InputHelper.AskNonNegativeNumber(
            "Triples",
            "How many of the hits were triples?");

        int homeRuns = InputHelper.AskNonNegativeNumber(
            "Home runs",
            "How many of the hits were home runs?");

        if (!IsValidHitBreakdown(hits, doubles, triples, homeRuns, atBats))
        {
            Console.WriteLine();
            Console.WriteLine("The stat line is not valid.");
            Console.WriteLine("Hits cannot be greater than at-bats.");
            Console.WriteLine("Doubles + triples + home runs cannot be greater than total hits.");
            ConsoleHelper.Pause();
            return;
        }

        int walks = InputHelper.AskNonNegativeNumber(
            "Walks",
            "Number of times the player reached base by walk.");

        int hitByPitch = InputHelper.AskNonNegativeNumber(
            "Hit by pitch",
            "Number of times the player reached base after being hit by a pitch.");

        int sacrificeFlies = InputHelper.AskNonNegativeNumber(
            "Sacrifice flies",
            "A fly ball that scores a runner but does not count as an at-bat.");

        int rbi = InputHelper.AskNonNegativeNumber(
            "Runs batted in",
            "Number of runs this player drove in.");

        int runsScored = InputHelper.AskNonNegativeNumber(
            "Runs scored",
            "Number of times this player crossed home plate.");

        PlayerGameStat stat = new PlayerGameStat
        {
            PlayerName = playerName,
            TeamName = teamName,
            Opponent = opponent,
            AtBats = atBats,
            Hits = hits,
            Doubles = doubles,
            Triples = triples,
            HomeRuns = homeRuns,
            Walks = walks,
            HitByPitch = hitByPitch,
            SacrificeFlies = sacrificeFlies,
            RunsBattedIn = rbi,
            RunsScored = runsScored
        };

        _manager.AddStat(stat);

        Console.WriteLine();
        Console.WriteLine("Stat line saved successfully.");
        ConsoleHelper.Pause();
    }

    private void ViewAllStatLines()
    {
        ConsoleHelper.PrintHeader("All Player Stat Lines");

        if (_manager.PlayerStats.Count == 0)
        {
            Console.WriteLine("No stat lines have been entered yet.");
            ConsoleHelper.Pause();
            return;
        }

        foreach (PlayerGameStat stat in _manager.PlayerStats)
        {
            BattingMetrics metrics = _calculator.Calculate(stat);

            Console.WriteLine($"ID #{stat.Id}: {stat.PlayerName}");
            Console.WriteLine($"{stat.TeamName} vs {stat.Opponent}");
            Console.WriteLine($"Line: {stat.Hits} H, {stat.HomeRuns} HR, {stat.RunsBattedIn} RBI, {stat.RunsScored} R");
            Console.WriteLine($"OPS: {ConsoleHelper.FormatStat(metrics.Ops)} | Grade: {metrics.Grade}");
            Console.WriteLine("----------------------------------------------");
        }

        ConsoleHelper.Pause();
    }

    private void ViewDetailedAnalysis()
    {
        ConsoleHelper.PrintHeader("Detailed Player Analysis");

        if (_manager.PlayerStats.Count == 0)
        {
            Console.WriteLine("No stat lines have been entered yet.");
            ConsoleHelper.Pause();
            return;
        }

        DisplayStatLineChoices();

        int id = InputHelper.AskNonNegativeNumber(
            "Enter the stat line ID to analyze",
            "Example: 1");

        PlayerGameStat? stat = _manager.FindById(id);

        if (stat == null)
        {
            Console.WriteLine("No stat line was found with that ID.");
            ConsoleHelper.Pause();
            return;
        }

        DisplayDetailedStatReport(stat);
        ConsoleHelper.Pause();
    }

    private void SearchPlayerStats()
    {
        ConsoleHelper.PrintHeader("Search Player Stat Lines");

        Console.WriteLine("Search by full or partial player name.");
        Console.WriteLine("Example: Devers, Rafa, Casas, Story");
        Console.WriteLine();

        string search = InputHelper.AskText(
            "Player search",
            "Example: Devers");

        List<PlayerGameStat> results = _manager.SearchByPlayerName(search);

        Console.WriteLine();

        if (results.Count == 0)
        {
            Console.WriteLine("No matching stat lines were found.");
            ConsoleHelper.Pause();
            return;
        }

        foreach (PlayerGameStat stat in results)
        {
            DisplayDetailedStatReport(stat);
            Console.WriteLine("----------------------------------------------");
        }

        ConsoleHelper.Pause();
    }

    private void DisplayDetailedStatReport(PlayerGameStat stat)
    {
        BattingMetrics metrics = _calculator.Calculate(stat);

        Console.WriteLine($"Player: {stat.PlayerName}");
        Console.WriteLine($"Team: {stat.TeamName}");
        Console.WriteLine($"Opponent: {stat.Opponent}");
        Console.WriteLine($"Date Entered: {stat.DateEntered:g}");
        Console.WriteLine();

        Console.WriteLine("Raw Stat Line");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine($"At-Bats: {stat.AtBats}");
        Console.WriteLine($"Hits: {stat.Hits}");
        Console.WriteLine($"Doubles: {stat.Doubles}");
        Console.WriteLine($"Triples: {stat.Triples}");
        Console.WriteLine($"Home Runs: {stat.HomeRuns}");
        Console.WriteLine($"Walks: {stat.Walks}");
        Console.WriteLine($"Hit By Pitch: {stat.HitByPitch}");
        Console.WriteLine($"Sacrifice Flies: {stat.SacrificeFlies}");
        Console.WriteLine($"RBI: {stat.RunsBattedIn}");
        Console.WriteLine($"Runs Scored: {stat.RunsScored}");
        Console.WriteLine();

        Console.WriteLine("Calculated Metrics");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine($"Singles: {metrics.Singles}");
        Console.WriteLine($"Total Bases: {metrics.TotalBases}");
        Console.WriteLine($"Batting Average: {ConsoleHelper.FormatStat(metrics.BattingAverage)}");
        Console.WriteLine($"On-Base Percentage: {ConsoleHelper.FormatStat(metrics.OnBasePercentage)}");
        Console.WriteLine($"Slugging Percentage: {ConsoleHelper.FormatStat(metrics.SluggingPercentage)}");
        Console.WriteLine($"OPS: {ConsoleHelper.FormatStat(metrics.Ops)}");
        Console.WriteLine($"Performance Grade: {metrics.Grade}");
        Console.WriteLine();

        Console.WriteLine("Plain-English Summary");
        Console.WriteLine("----------------------------------------------");
        Console.WriteLine(GetSummary(metrics));
    }

    private void DisplayStatLineChoices()
    {
        Console.WriteLine("Available Stat Lines");
        Console.WriteLine("----------------------------------------------");

        foreach (PlayerGameStat stat in _manager.PlayerStats)
        {
            Console.WriteLine($"{stat.Id}. {stat.PlayerName} - {stat.TeamName} vs {stat.Opponent}");
        }

        Console.WriteLine();
    }

    private bool IsValidHitBreakdown(
        int hits,
        int doubles,
        int triples,
        int homeRuns,
        int atBats)
    {
        if (hits > atBats)
        {
            return false;
        }

        if (doubles + triples + homeRuns > hits)
        {
            return false;
        }

        return true;
    }

    private string GetSummary(BattingMetrics metrics)
    {
        return metrics.Grade switch
        {
            PerformanceGrade.Elite =>
                "Elite offensive game. The player created major value through power, base reaching, or both.",

            PerformanceGrade.Strong =>
                "Strong offensive game. The player contributed well and produced above-average results.",

            PerformanceGrade.Average =>
                "Average offensive game. The player contributed, but the overall production was not dominant.",

            _ =>
                "Needs improvement. The player had limited offensive production in this stat line."
        };
    }
}