// <summary>
// This is the main entry point for the Log Analyzer application.
using System;

public class LogMainMenu{
    
    public static void Main(string[] args)
    {
        LogManager manager = new LogManager();
        LogTester tester = new LogTester();
        manager.LoadLog();
    
        while (true)
        {
            Console.Write("-------------------- Log Analyzer -------------------\n");
            Console.WriteLine("Please select an option/If you are unsure or log file is empty, select 7 for Testing Menu:");
            Console.WriteLine("1. View All Logs");
            Console.WriteLine("2. Filter Logs");
            Console.WriteLine("3. Search Messages");
            Console.WriteLine("4. Popular Log Level");
            Console.WriteLine("5. Generate Report");
            Console.WriteLine("6. Clear Report Logs");
            Console.WriteLine("7. Testing Menu");
            Console.WriteLine("8. Exit");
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
                    manager.mostpopularLogLevel();
                    break;
                case "5":
                    manager.GenerateReport();
                    break;
                case "6":
                    manager.ClearLogs();
                    break;
                case "7":
                    tester.TestingMenu();
                    break;
                case "8":
                    Console.WriteLine("Exiting the Log Analyzer. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break; 

            }

        }
    }
}