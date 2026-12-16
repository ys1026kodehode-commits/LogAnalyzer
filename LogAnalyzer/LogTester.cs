using System;
public class LogTester // Class to handle the testing menu functionality
{
    public void TestingMenu() // FOR TESTING PURPOSES ONLY
    {
        while (true)
        {
            Console.WriteLine($"-----------------------------------------------------");
            Console.WriteLine("Testing Menu:");
            Console.WriteLine("1. Generate Random Logs");
            Console.WriteLine("2. Clear Test Log File");
            Console.WriteLine("3. Back to Main Menu");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"-----------------------------------------------------");
                    Console.WriteLine("Enter the number of random logs to generate:");
                    if (int.TryParse(Console.ReadLine(), out int numberOfLogs))
                    {
                        RandomLogGenerator(numberOfLogs);
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please enter a valid number.");
                    }
                    break;
                case "2":
                    ClearLogFile();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
    public void RandomLogGenerator(int numberOfLogs) // FOR TESTING PURPOSES ONLY
        {
            string[] logLevels = { "INFO", "WARNING", "ERROR", "DEBUG" };
            Random random = new Random();

            using (StreamWriter writer = new StreamWriter("TestLog.log"))
            {
                for (int i = 0; i < numberOfLogs; i++)
                {
                    DateTime timestamp = DateTime.Now.AddMinutes(-random.Next(0, 10000));
                    string logLevel = logLevels[random.Next(logLevels.Length)];
                    string message = $"Random log message {i + 1}";

                    writer.WriteLine($"{timestamp:yyyy-MM-dd HH:mm:ss}|{logLevel}|{message}");
                }
            }

            Console.WriteLine($"{numberOfLogs} random logs generated and saved to TestLog.log.");
        }


        public void ClearLogFile() // FOR TESTING PURPOSES ONLY
        {
            File.WriteAllText("TestLog.log", string.Empty);
            Console.WriteLine("TestLog.log file cleared.");
        }

}
