namespace BaseballPerformanceAnalyzer.Models;

public class PlayerGameStat
{ 
    public int Id { get; set; }
    public string PlayerName { get; set; } = "";
    public string TeamName { get; set; } = "";
    public string Opponent { get; set; } = "";

    public int AtBats { get; set; }
    public int Hits { get; set; }
    public int Doubles { get; set; }
    public int Triples { get; set; }
    public int HomeRuns { get; set; }
    public int Walks { get; set; }
    public int HitByPitch { get; set; }
    public int SacrificeFlies { get; set; }
    public int RunsBattedIn { get; set; }
    public int RunsScored { get; set; }

    public DateTime DateEntered { get; set; } = DateTime.Now;
}