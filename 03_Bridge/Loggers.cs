namespace Bridge;

// Abstraction (мост): хранит ссылку на реализацию ILogWriter
public abstract class ShopLogger
{
    protected readonly ILogWriter Writer;

    protected ShopLogger(ILogWriter writer) => Writer = writer;

    protected abstract string Source { get; }

    public void Info(string message) => Log(LogLevel.Info, message);
    public void Warning(string message) => Log(LogLevel.Warning, message);
    public void Error(string message) => Log(LogLevel.Error, message);

    protected void Log(LogLevel level, string message) =>
        Writer.Write(new LogEntry(DateTime.Now, level, Source, message));
}

// Уточненная абстракция: логирование заказов
public class OrderLogger : ShopLogger
{
    public OrderLogger(ILogWriter writer) : base(writer) { }

    protected override string Source => "Orders";

    public void OrderCreated(int id, decimal total) =>
        Info($"Создан заказ #{id} на сумму {total:F2} руб.");

    public void OrderCancelled(int id, string reason) =>
        Warning($"Заказ #{id} отменен: {reason}");
}

// Уточненная абстракция: логирование пользователей
public class UserLogger : ShopLogger
{
    public UserLogger(ILogWriter writer) : base(writer) { }

    protected override string Source => "Users";

    public void LoggedIn(string login) => Info($"Пользователь {login} вошел в систему");

    public void LoginFailed(string login) => Error($"Неудачная попытка входа: {login}");
}