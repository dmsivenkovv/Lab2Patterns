namespace Composite;

// Component: общий интерфейс для Продукта и Коробки
public interface IPackageItem
{
    string Name { get; }
    decimal GetPrice();
    void Print(int indent = 0);
}

// Leaf: простой продукт (без упаковки)
public class Product : IPackageItem
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public decimal GetPrice() => Price;

    public void Print(int indent = 0) =>
        Console.WriteLine($"{new string(' ', indent)}- {Name}: {Price:F2} руб.");
}

// Composite: коробка содержит продукты и другие коробки
public class Box : IPackageItem
{
    private readonly List<IPackageItem> _items = new();

    public string Name { get; }
    public decimal PackagingPrice { get; }
    public IReadOnlyList<IPackageItem> Items => _items;

    public Box(string name, decimal packagingPrice = 0m)
    {
        Name = name;
        PackagingPrice = packagingPrice;
    }

    public Box Add(IPackageItem item)
    {
        _items.Add(item);
        return this;
    }

    public decimal GetPrice() => PackagingPrice + _items.Sum(i => i.GetPrice());

    public void Print(int indent = 0)
    {
        string pad = new string(' ', indent);
        Console.WriteLine($"{pad}[Коробка] {Name} (упаковка {PackagingPrice:F2} руб.), итого: {GetPrice():F2} руб.");
        foreach (var item in _items)
            item.Print(indent + 2);
    }
}

// Заказ: может содержать и простые продукты, и составные коробки
public class Order
{
    private readonly List<IPackageItem> _items = new();

    public int Id { get; }

    public Order(int id) => Id = id;

    public Order Add(IPackageItem item)
    {
        _items.Add(item);
        return this;
    }

    public decimal GetTotalPrice() => _items.Sum(i => i.GetPrice());

    public void Print()
    {
        Console.WriteLine($"Заказ #{Id}:");
        foreach (var item in _items)
            item.Print(2);
        Console.WriteLine($"ИТОГО по заказу: {GetTotalPrice():F2} руб.");
    }
}