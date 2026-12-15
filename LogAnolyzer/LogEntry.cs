// LogEntry.cs
// Represents a single log entry with timestamp, log level, and message.
public class LogEntry
{

    public DateTime Timestamp { get; set; }
    public string LogLevel { get; set; }
    public string Message { get; set; }

    public LogEntry(DateTime timestamp, string logLevel, string message)
    {
        Timestamp = timestamp;
        LogLevel = logLevel;
        Message = message;
    }
}



