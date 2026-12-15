// <summary>
// This is the main entry point for the Log Analyzer application.
using System;

public class LogMainMenu{
    
    public static void Main(string[] args)
    {
        LogManager manager = new LogManager();
    
        while (true)
        {
            Console.Write("");
            Console.WriteLine("Please select an option:");
            Console.WriteLine("1. View All Logs");
            Console.WriteLine("2. Filter Logs");
            Console.WriteLine("3. Search Messages");
            Console.WriteLine("4. Generate Report");
            Console.WriteLine("5. Clear Report Logs");
            Console.WriteLine("6. Exit");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    manager.LoadLog();
                    manager.ViewAllLogs();
                    break;
                case "2":
                    manager.LoadLog();
                    manager.FilterLogs();
                    break;
                case "3":       
                    manager.LoadLog();
                    manager.SearchMessages();
                    break;
                case "4":
                    manager.LoadLog();
                    manager.GenerateReport();
                    break;
                case "5":
                    manager.LoadLog();
                    manager.ClearLogs();
                    break;
                case "6":
                    Console.WriteLine("Exiting the Log Analyzer. Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break; 

            }

        }
    }
}