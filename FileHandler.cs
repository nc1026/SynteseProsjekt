public class FileHandler
{
    public const string LogsPath = "events.txt";
    public const string ReportsPath = "report.txt";

    private bool CheckIfFileExists(string path)
    {
        return File.Exists(path);
    }

    public List<string> ReadLogFile(string path)
    {
        if (!CheckIfFileExists(path))
        {
            LogService service = new LogService();
            service.PopulateLogs();
        }

        return File.ReadAllLines(path).ToList();
    }

    public void WriteLogFile(string path, List<string> convertedLogs)
    {
        File.WriteAllLines(path, convertedLogs);
    }
    
    public void WriteStatisticsFile(string path, StatisticsStruct statisticsStruct)
    {
        List<string> stats = new List<string>();
        stats.Add($"Total Count: {statisticsStruct.TotalCount}");
        stats.Add($"Info Count: {statisticsStruct.InfoCount}");
        stats.Add($"Warning Count: {statisticsStruct.WarningCount}");
        stats.Add($"Error Count: {statisticsStruct.ErrorCount}");
        stats.Add($"Contains Errors: {statisticsStruct.ContainsErrors}");

        File.WriteAllLines(path, stats);
    }
}