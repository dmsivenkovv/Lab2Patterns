using System.Reflection;
using Proxy;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IProductService real = new ProductService();
var sharedCache = new Dictionary<string, decimal>();

IProductService guest = ServiceProxy.Wrap(real, "guest", sharedCache);
IProductService admin = ServiceProxy.Wrap(real, "admin", sharedCache);

Console.WriteLine("=== 1. Кэширование: гость читает цену дважды ===");
Console.WriteLine($"Цена: {guest.GetPrice("Смартфон")}");
Console.WriteLine($"Цена: {guest.GetPrice("Смартфон")}");

Console.WriteLine("\n=== 2. Защита: гость пытается удалить товар ===");
TryRun(() => guest.DeleteProduct("Наушники"));

Console.WriteLine("\n=== 3. Администратор меняет цену (кэш сбрасывается) ===");
admin.SetPrice("Смартфон", 23000m);
Console.WriteLine($"Цена: {guest.GetPrice("Смартфон")}");

Console.WriteLine("\n=== 4. Ошибка из реального объекта ===");
TryRun(() => guest.GetPrice("Холодильник"));

static void TryRun(Action action)
{
    try
    {
        action();
    }
    catch (Exception ex)
    {
        var inner = ex is TargetInvocationException t && t.InnerException != null ? t.InnerException : ex;
        Console.WriteLine($"Ошибка: {inner.Message}");
    }
}