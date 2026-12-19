namespace Proxy;

// Реальный объект (Real Subject)
public class ProductService : IProductService
{
    private readonly Dictionary<string, decimal> _prices = new()
    {
        ["Смартфон"] = 25000m,
        ["Наушники"] = 4500m
    };

    public decimal GetPrice(string product)
    {
        Console.WriteLine($"  [REAL] запрос цены '{product}' в БД...");
        Thread.Sleep(100); // имитация медленного обращения к БД

        if (!_prices.TryGetValue(product, out var price))
            throw new KeyNotFoundException($"Товар '{product}' не найден");

        return price;
    }

    public void SetPrice(string product, decimal price)
    {
        Console.WriteLine($"  [REAL] обновление цены '{product}'");
        _prices[product] = price;
    }

    public void DeleteProduct(string product)
    {
        Console.WriteLine($"  [REAL] удаление '{product}'");
        _prices.Remove(product);
    }
}