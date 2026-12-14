#nullable enable

public class LogService
{
    private FileHandler fileHandler = new FileHandler();
    private List<Log> logs = fileHandler.ReadLogFile(LogsPath);

    public List<Log> PopulateLogs()
    {
        List<Log> logList = new List<Log>
        {
            new Log("INFO", "Checkout", "Application started"),
            new Log("WARNING", "Inventory", "Only 3 products remaining"),
            new Log("ERROR", "Payments", "Payment request failed"),
            new Log("INFO", "Inventory", "Product loaded"),
            new Log("ERROR", "Checkout", "Unable to complete order"),
            new Log("WARNING", "Payments", "Payment response was slow"),
            new Log("INFO", "Checkout", "User opened checkout"),
            new Log("ERROR", "Inventory", "Product file could not be read"),
            new Log("INFO", "Payments", "Payment service connected"),
            new Log("WARNING", "Checkout", "Basket contains no products")
        };

        List<string> convertedLogs = new List<string>();

        foreach (var log in logList)
        {
            convertedLogs.Add(ParseToText(log));
        }
        fileHandler.WriteLogFile(LogsPath, convertedLogs);
    }
    public List<Log> GetAllLogs()
    {
        return logs.ToList();
    }
    public IEnumerable<Log> GetSortedLogs(bool level, bool source)
    {
        if (level)
        {
            return logs.OrderBy(a => a.Level);
        }
        else if (source)
        {
            return logs.OrderBy(a => a.Source);
        }
    }
    public IEnumerable<Log> SearchLogsForText(string text)
    {
        return logs.Where(a => a.Message.Contains(text, StringComparison.OrdinalIgnoreCase));
    }
    public StatisticsStruct GetLogStatistics()
    {
        StatisticsStruct stats = new StatisticsStruct
        {
            TotalCount = logs.Count,
            InfoCount = logs.Count(a => a.Level == "INFO"),
            WarningCount = logs.Count(a => a.Level == "WARNING"),
            ErrorCount = logs.Count(a => a.Level == "ERROR"),
            ContainsErrors = stats.ErrorCount != 0
        };
        return stats;
    }
    public Log? ParseToLog(string text)
    {
        try
        {
            string[] logArray = text.Split('|');
            if (logArray.Length == 3)
            {
                return new Log(logArray[0], logArray[1], logArray[2]);
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine("Corrupt data");
        }
    }
    public string? ParseToText(Log log)
    {
        try
        {
            if (log != null)
            {
                return $"{log.Level}|{log.Source}|{log.Message}";
            }
            return null;
        }
        catch (Exception e)
        {
            Console.WriteLine("Corrupt data");
        }
    }
}

public struct StatisticsStruct
{
    public int TotalCount {get; set;}
    public int InfoCount {get; set;}
    public int WarningCount {get; set;}
    public int ErrorCount {get; set;}
    public bool ContainsErrors {get; set;}
}