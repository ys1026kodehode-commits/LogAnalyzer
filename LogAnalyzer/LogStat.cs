using System;
public class LogStat // Class to handle the statistics menu functionality
{
    private List<LogEntry> logs;

    public LogStat(List<LogEntry> logs)
    {
        this.logs = logs;
    }

    public void StatisticMenu()
    {
        while (true)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine("Statistics Menu:");
            Console.WriteLine("1. Total Logs");
            Console.WriteLine("2. Log Level Counts");
            Console.WriteLine("3. Most Popular Log Level");
            Console.WriteLine("4. Log Level Percentages");
            Console.WriteLine("5. Latest Log Timestamp");
            Console.WriteLine("6. Back to Main Menu");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    StatisticsTotalLogs();
                    break;
                case "2":
                    StatisticsLogLevelCounts();
                    break;
                case "3":
                    StatisticsMostPopularLogLevel();
                    break;
                case "4":
                    StatisticsLogLevelPercentages();
                    break;
                case "5":
                    StatisticsLatestLogTimestamp();
                    break;
                case "6":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    public void StatisticsTotalLogs()
    {
        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine($"Total number of logs: {logs.Count}");
    }
    public void StatisticsLogLevelCounts()
    {
        var logLevelCounts = logs.GroupBy(log => log.LogLevel)
                                 .Select(group => new { LogLevel = group.Key, Count = group.Count() })
                                 .ToList();

        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("Log Level Counts:");
        
        foreach (var logLevelCount in logLevelCounts)
        {
            Console.WriteLine($"Log Level: {logLevelCount.LogLevel}, Count: {logLevelCount.Count}");
        }
    }

    public void StatisticsMostPopularLogLevel()
    {
        var mostPopularLogLevel = logs.GroupBy(log => log.LogLevel)
                                      .OrderByDescending(group => group.Count())
                                      .FirstOrDefault();

        if (mostPopularLogLevel != null)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine($"Most popular log level: {mostPopularLogLevel.Key} with {mostPopularLogLevel.Count()} occurrences.");
        }
        else
        {
            Console.WriteLine("No logs available to determine the most popular log level.");
        }
    }
    public void StatisticsLogLevelPercentages()
    {
        int totalLogs = logs.Count;
        var logLevelCounts = logs.GroupBy(log => log.LogLevel)
                                 .Select(group => new { LogLevel = group.Key, Count = group.Count() })
                                 .ToList();

        Console.WriteLine($"-----------------------------------------------------");
        Console.WriteLine("Log Level Percentages:");
        
        foreach (var logLevelCount in logLevelCounts)
        {
            double percentage = (double)logLevelCount.Count / totalLogs * 100;
            Console.WriteLine($"Log Level: {logLevelCount.LogLevel}, Percentage: {percentage:F2}%");
        }
    }
    public void StatisticsLatestLogTimestamp()
    {
        var latestLog = logs.OrderByDescending(log => log.Timestamp).FirstOrDefault();

        if (latestLog != null)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine($"Latest log timestamp: {latestLog.Timestamp}");
        }
        else
        {
            Console.WriteLine("No logs available to determine the latest timestamp.");
        }
    }
    
}
