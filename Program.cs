LogService service = new LogService();
PrintHelper printer = new PrintHelper();

service.LoadLogs();

MainMenu();

void MainMenu()
{
    while (true)
    {
        printer.PrintMenu();

        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            foreach (var log in service.GetAllLogs())
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "2")
        {
            foreach (var log in service.GetLogsByLevel("INFO"))
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "3")
        {
            foreach (var log in service.GetLogsByLevel("WARNING"))
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "4")
        {
            foreach (var log in service.GetLogsByLevel("ERROR"))
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "5")
        {
            foreach (var log in service.GetSortedLogs(true, false))
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "6")
        {
            foreach (var log in service.GetSortedLogs(false, true))
            {
                printer.PrintLog(log);
            }
        }
        else if (choice == "7")
        {
            SearchMenu();
            break;
        }
        else if (choice == "8")
        {
            StatisticsMenu();
            break;
        }
        else if (choice == "9")
        {
            break;
        }
        else
        {
            Console.WriteLine("Invalid input");
        }
    }
}

void SearchMenu()
{
    while (true)
    {
        printer.PrintSearchMenu();

        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            Console.WriteLine();
            Console.Write("Enter search term: ");
            string? term = Console.ReadLine();

            var logs = service.SearchLogsForText(term, null, null);
            
            if (logs.Count() > 0)
            {
                foreach (var log in logs)
                {
                    printer.PrintLog(log);
                }
            }
            else
            {
                Console.WriteLine("No logs found");
            }
        }
        else if (choice == "2")
        {
            Console.WriteLine();
            Console.Write("Enter search term: ");
            string? term = Console.ReadLine();

            var logs = service.SearchLogsForText(null, term, null);
            
            if (logs.Count() > 0)
            {
                foreach (var log in logs)
                {
                    printer.PrintLog(log);
                }
            }
            else
            {
                Console.WriteLine("No logs found");
            }
        }
        else if (choice == "3")
        {
            Console.WriteLine();
            Console.Write("Enter search term: ");
            string? term = Console.ReadLine();

            var logs = service.SearchLogsForText(null, null, term);
            
            if (logs.Count() > 0)
            {
                foreach (var log in logs)
                {
                    printer.PrintLog(log);
                }
            }
            else
            {
                Console.WriteLine("No logs found");
            }
        }
        else if (choice == "4")
        {
            MainMenu();
            break;
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }
    }
}

void StatisticsMenu()
{
    while (true)
    {
        printer.PrintStatisticsMenu();

        string? choice = Console.ReadLine();

        if (choice == "1")
        {
            StatisticsStruct stats = service.GetLogStatistics();
            printer.PrintStatisticsReport(stats);
        }
        else if (choice == "2")
        {
            StatisticsStruct stats = service.GetLogStatistics();
            FileHandler fileHandler = new FileHandler();
            fileHandler.WriteStatisticsFile(FileHandler.ReportsPath, stats);
        }
        else if (choice == "3")
        {
            MainMenu();
            break;
        }
        else
        {
            Console.WriteLine("Invalid Input");
        }
    }
}