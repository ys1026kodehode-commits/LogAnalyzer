// LogEntry.cs
// Represents a single log entry with timestamp, log level, and message.
public class LogEntry
{

    public DateTime Timestamp { get; }
    public string LogLevel { get; }
    public string Message { get; }

    public LogEntry(DateTime timestamp, string logLevel, string message)
    {
        Timestamp = timestamp;
        LogLevel = logLevel;
        Message = message;
    }
}



