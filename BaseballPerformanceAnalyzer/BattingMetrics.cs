using BaseballPerformanceAnalyzer.Models;

namespace BaseballPerformanceAnalyzer.Models;

public class BattingMetrics
{ 
    public int Singles { get; set; }
    public int TotalBases { get; set; }

    public double BattingAverage { get; set; }
    public double OnBasePercentage { get; set; }
    public double SluggingPercentage { get; set; }
    public double Ops { get; set; }

    public PerformanceGrade Grade { get; set; }
}