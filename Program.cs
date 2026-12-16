LogService service = new LogService();
PrintHelper printer = new PrintHelper();

service.LoadLogs();
printer.PrintMenu();

foreach (var log in service.GetAllLogs())
{
    printer.PrintLog(log);
}

StatisticsStruct stats = service.GetLogStatistics();
printer.PrintStatisticsReport(stats);

FileHandler fileHandler = new FileHandler();
fileHandler.WriteStatisticsFile(FileHandler.ReportsPath, stats);