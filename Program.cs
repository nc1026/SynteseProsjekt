public readonly string LogsPath = "events.txt";
public readonly string ReportsPath = "report.txt";

LogService service = new LogService();
PrintHelper printer = new PrintHelper();

printer.PrintMenu();