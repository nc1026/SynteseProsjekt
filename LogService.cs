#nullable enable

public class LogService
{
    private List<Log> logs = new List<Log>();

    public void PopulateLogs()
    {
        FileHandler fileHandler = new FileHandler();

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
            var converted = ParseToText(log);
            if (!string.IsNullOrWhiteSpace(converted))
            {
                convertedLogs.Add(converted);
            }
        }
        fileHandler.WriteLogFile(FileHandler.LogsPath, convertedLogs);
    }

    public bool LoadLogs()
    {
        try
        {
            FileHandler fileHandler = new FileHandler();
            logs.Clear();
            foreach (var log in fileHandler.ReadLogFile(FileHandler.LogsPath))
            {
                var converted = ParseToLog(log);
                if (converted != null)
                {
                    logs.Add(converted);
                }
            }
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
    }

    public List<Log> GetAllLogs()
    {
        return logs.ToList();
    }

    public IEnumerable<Log>? GetSortedLogs(bool level, bool source)
    {
        if (level)
        {
            return logs.OrderBy(a => a.Level);
        }
        else if (source)
        {
            return logs.OrderBy(a => a.Source);
        }
        else
        {
            return null;
        }
    }

    public IEnumerable<Log> GetLogsByLevel(string input)
    {
        return logs.Where(a => a.Level == input);
    }

    public IEnumerable<Log> GetLogsBySource(string input)
    {
        return logs.Where(a => a.Source == input);
    }

    public IEnumerable<Log>? SearchLogsForText(string? level, string? source, string? message)
    {
        if (!string.IsNullOrEmpty(level))
        {
            return logs.Where(a => a.Level.Contains(level, StringComparison.OrdinalIgnoreCase));
        }
        else if (!string.IsNullOrEmpty(source))
        {
            return logs.Where(a => a.Source.Contains(source, StringComparison.OrdinalIgnoreCase));
        }
        else if (!string.IsNullOrEmpty(message))
        {
            return logs.Where(a => a.Message.Contains(message, StringComparison.OrdinalIgnoreCase));
        }
        else
        {
            return null;
        }
    }
    
    public StatisticsStruct GetLogStatistics()
    {
        StatisticsStruct stats = new StatisticsStruct
        {
            TotalCount = logs.Count,
            InfoCount = logs.Count(a => a.Level == "INFO"),
            WarningCount = logs.Count(a => a.Level == "WARNING"),
            ErrorCount = logs.Count(a => a.Level == "ERROR"),
            ContainsErrors = logs.Count(a => a.Level == "ERROR") != 0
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
            return null;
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
            return null;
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