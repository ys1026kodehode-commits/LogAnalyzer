// <summary>
// This is the main entry point for the Log Analyzer application.
using System;

public class LogMainMenu{
    
    public static void Main(string[] args)
    {
        LogManager manager = new LogManager();
        LogTester tester = new LogTester();
        ReportMenu reportMenu = new ReportMenu(manager.GetLogs());
        LogStat logStat = new LogStat(manager.GetLogs());
        manager.LoadLog();
    
        while (true)
        {
            Console.Write("-------------------- Log Analyzer -------------------\n");
            Console.WriteLine("Please select an option/If you are unsure or log file is empty, select 7 for Testing Menu:");
            Console.WriteLine("1. View All Logs");
            Console.WriteLine("2. Filter Logs");
            Console.WriteLine("3. Search Messages");
            Console.WriteLine("4. Log Statistics");
            Console.WriteLine("5. Report Menu");
            Console.WriteLine("6. Testing Menu");
            Console.WriteLine("7. Exit");
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    manager.ViewAllLogs();
                    break;
                case "2":
                    manager.FilterLogs();
                    break;
                case "3":       
                    manager.SearchMessages();
                    break;
                case "4":
                    logStat.StatisticMenu();
                    break;
                case "5":
                    reportMenu.ReportMenu1();
                    break;
                case "6":
                    tester.TestingMenu();
                    break;
                case "7":
                    Console.WriteLine("Exiting the Log Analyzer. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break; 

            }

        }
    }
}