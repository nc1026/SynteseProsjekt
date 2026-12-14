public class PrintHelper
{
    public void PrintMenu()
    {
        
    }
    public void PrintStatisticsMenu()
    {
        
    }
    public void PrintSortMenu()
    {
        
    }
    public void PrintStatisticsReport(StatisticsStruct statisticsStruct)
    {
        Console.WriteLine($"\n-- Statistics: --");
        Console.WriteLine($"Total Count: {statisticsStruct.TotalCount}");
        Console.WriteLine($"Info Count: {statisticsStruct.InfoCount}");
        Console.WriteLine($"Warning Count: {statisticsStruct.WarningCount}");
        Console.WriteLine($"Error Count: {statisticsStruct.ErrorCount}");
        Console.WriteLine($"Contains Errors: {statisticsStruct.ContainsErrors}");
    }
    public void PrintLog(Log log)
    {
        Console.WriteLine($"\n-- Log: --");
        Console.WriteLine($"Level: {log.Level}");
        Console.WriteLine($"Source: {log.Source}");
        Console.WriteLine($"Message: {log.Message}");
    }
}