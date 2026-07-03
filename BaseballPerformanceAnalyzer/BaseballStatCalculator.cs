using BaseballPerformanceAnalyzer.Models;

namespace BaseballPerformanceAnalyzer.Services;

public class BaseballStatCalculator
{
    public BattingMetrics Calculate(PlayerGameStat stat)
    { 
        int singles = stat.Hits - stat.Doubles - stat.Triples - stat.HomeRuns;

        if (singles < 0)
        {
            singles = 0;
        }

        int totalBases = singles + (stat.Doubles * 2) + (stat.Triples * 3) + (stat.HomeRuns * 4);

        double battingAverage = SafeDivide(stat.Hits, stat.AtBats);

        double onBasePercentage = SafeDivide(stat.Hits + stat.Walks + stat.HitByPitch, stat.AtBats + stat.Walks + stat.HitByPitch +stat.SacrificeFlies);

        double sluggingPercentage = SafeDivide(totalBases, stat.AtBats);

        double ops = onBasePercentage + sluggingPercentage;

        return new BattingMetrics
        {
            Singles = singles,
            TotalBases = totalBases,
            BattingAverage = battingAverage,
            OnBasePercentage = onBasePercentage,
            SluggingPercentage = sluggingPercentage,
            Ops = ops,
            Grade = GetGrade(ops)
        };
    }

    private double SafeDivide(double numerator, double denominator)
    {
        if (denominator == 0)
        { 
            return 0;
        }

        return numerator / denominator;
    }

    private PerformanceGrade GetGrade(double ops)
    {
        if (ops >= 0.900)
        { 
            return PerformanceGrade.Elite;
        }

        if (ops >= 0.800)
        { 
            return PerformanceGrade.Strong;
        }

        if (ops >= 0.700)
        { 
            return PerformanceGrade.Average;
        }

        return PerformanceGrade.NeedsImprovement;
    }
}