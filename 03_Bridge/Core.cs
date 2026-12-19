namespace Bridge;

public enum LogLevel { Info, Warning, Error }

public record LogEntry(DateTime Time, LogLevel Level, string Source, string Message);

// Implementor: интерфейс реализации (КУДА писать лог)
public interface ILogWriter
{
    void Write(LogEntry entry);
}