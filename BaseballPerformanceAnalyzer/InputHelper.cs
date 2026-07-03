namespace BaseballPerformanceAnalyzer.Utilities;

public static class InputHelper
{
    public static string AskText(string label, string example)
    {
        Console.WriteLine(label);
        Console.WriteLine(example);
        Console.Write("> ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return "Not Provided";
        }

        return input.Trim();
    }

    public static int AskNonNegativeNumber(string label, string explanation)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(label);
            Console.WriteLine(explanation);
            Console.Write("> ");

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number) && number >= 0)
            {
                return number;
            }

            Console.WriteLine("Please enter 0 or a positive number.");
        }
    }
}