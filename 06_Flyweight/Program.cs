using Flyweight;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var modelCache = new FlyweightCache<(string Name, string Manufacturer), ProductModel>(LoadModel);

var catalog = new[]
{
    ("Смартфон", "Samsung"),
    ("Наушники", "Sony"),
    ("Книга C#", "Питер"),
};

var rnd = new Random(42);
var warehouse = new List<WarehouseItem>();

for (int i = 1; i <= 10_000; i++)
{
    var key = catalog[rnd.Next(catalog.Length)];
    ProductModel model = modelCache.Get(key);   // общий объект из кэша

    warehouse.Add(new WarehouseItem(
        i,
        $"SN-{i:D6}",
        rnd.Next(100, 30_000),
        $"A{rnd.Next(1, 50)}",
        model));
}

Console.WriteLine($"Единиц товара на складе: {warehouse.Count}");
Console.WriteLine($"Объектов ProductModel в памяти: {modelCache.Count}");
Console.WriteLine($"Попаданий в кэш: {modelCache.Hits}, промахов: {modelCache.Misses}");

var first = warehouse.First(w => w.Model.Name == "Смартфон").Model;
var last = warehouse.Last(w => w.Model.Name == "Смартфон").Model;
Console.WriteLine($"Две единицы 'Смартфон' ссылаются на один объект: {ReferenceEquals(first, last)}");

static ProductModel LoadModel((string Name, string Manufacturer) key)
{
    Console.WriteLine($"  [БД] загрузка модели: {key.Name} ({key.Manufacturer})");
    return new ProductModel(key.Name, key.Manufacturer, 1.2, $"photos/{key.Name}.jpg");
}