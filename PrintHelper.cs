public class PrintHelper
{
    public void PrintMenu()
    {
        Console.WriteLine();
        Console.WriteLine("-- Main Menu: --");
        Console.WriteLine("1 - Show all logs");
        Console.WriteLine("2 - Show all INFO");
        Console.WriteLine("3 - Show all WARNING");
        Console.WriteLine("4 - Show all ERROR");
        Console.WriteLine("5 - Sort by Level");
        Console.WriteLine("6 - Sort by Source");
        Console.WriteLine("7 - Go to search");
        Console.WriteLine("8 - Go to statistics");
        Console.WriteLine("9 - Quit");
        Console.Write("Choice: ");
    }

    public void PrintStatisticsMenu()
    {
        Console.WriteLine();
        Console.WriteLine("-- Statistics Menu --");
        Console.WriteLine("1 - Show statistics");
        Console.WriteLine("2 - Save statistics to file");
        Console.WriteLine("3 - Back to Main Menu");
        Console.Write("Choice: ");
    }

    public void PrintSearchMenu()
    {
        Console.WriteLine();
        Console.WriteLine("-- Search Menu: --");
        Console.WriteLine("1 - Search Level");
        Console.WriteLine("2 - Search Source");
        Console.WriteLine("3 - Search for phrase");
        Console.WriteLine("4 - Back to Main Menu");
        Console.Write("Choice: ");
    }

    public void PrintStatisticsReport(StatisticsStruct statisticsStruct)
    {
        Console.WriteLine();
        Console.WriteLine("-- Statistics: --");
        Console.WriteLine($"Total Count: {statisticsStruct.TotalCount}");
        Console.WriteLine($"Info Count: {statisticsStruct.InfoCount}");
        Console.WriteLine($"Warning Count: {statisticsStruct.WarningCount}");
        Console.WriteLine($"Error Count: {statisticsStruct.ErrorCount}");
        Console.WriteLine($"Contains Errors: {statisticsStruct.ContainsErrors}");
    }
    
    public void PrintLog(Log log)
    {
        Console.WriteLine();
        Console.WriteLine("-- Log: --");
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
    }
}