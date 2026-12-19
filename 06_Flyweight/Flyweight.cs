namespace Flyweight;

// Flyweight: внутреннее (общее) состояние модели товара
public sealed record ProductModel(string Name, string Manufacturer, double VolumeLiters, string PhotoPath);

// Внешнее состояние: уникальные данные каждой единицы товара
public record WarehouseItem(int Id, string SerialNumber, decimal Price, string Shelf, ProductModel Model);

// Кэш-фабрика (Flyweight Factory): создает каждый объект один раз и отдает общий экземпляр
public class FlyweightCache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> _cache = new();
    private readonly Func<TKey, TValue> _factory;

    public int Hits { get; private set; }
    public int Misses { get; private set; }
    public int Count => _cache.Count;

    public FlyweightCache(Func<TKey, TValue> factory) => _factory = factory;

    public TValue Get(TKey key)
    {
        if (_cache.TryGetValue(key, out var value))
        {
            Hits++;
            return value;
        }

        Misses++;
        value = _factory(key);
        _cache[key] = value;
        return value;
    }
}