namespace Bridge;

// Абстрактный класс с общим поведением логирования (формат записи)
public abstract class LogWriterBase : ILogWriter
{
    public void Write(LogEntry entry)
    {
        string line = Format(entry);
        WriteLine(line);
    }

    protected virtual string Format(LogEntry e) =>
        $"[{e.Time:yyyy-MM-dd HH:mm:ss}] [{e.Level,-7}] [{e.Source}] {e.Message}";

    // Специфический метод, который реализуют потомки
    protected abstract void WriteLine(string line);
}

public class ConsoleLogWriter : LogWriterBase
{
    protected override void WriteLine(string line) => Console.WriteLine(line);
}

public class FileLogWriter : LogWriterBase
{
    private readonly string _path;

    public FileLogWriter(string path)
    {
        _path = path;
        var dir = Path.GetDirectoryName(Path.GetFullPath(path));
        if (dir != null) Directory.CreateDirectory(dir);
    }

    protected override void WriteLine(string line) =>
        File.AppendAllText(_path, line + Environment.NewLine);
}

// Заглушка для записи в БД
public class DatabaseLogWriter : LogWriterBase
{
    protected override void WriteLine(string line) =>
        Console.WriteLine($"[DB INSERT] {line}");
}