namespace BaseballPerformanceAnalyzer.Utilities;

public static class ConsoleHelper
{
    public static void PrintHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("==============================================");
        Console.WriteLine($"   {title}");
        Console.WriteLine("==============================================");
        Console.WriteLine();
    }

    public static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to continue...");
        Console.ReadLine();
    }

    public static string FormatStat(double value)
    {
        return value.ToString("0.000");
    }
}