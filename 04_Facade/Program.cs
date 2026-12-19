using Facade;

Console.OutputEncoding = System.Text.Encoding.UTF8;

using var shop = new ShopDataGateway();

if (!shop.GetProducts().Any())
{
    shop.AddProduct("Смартфон", 25000m);
    shop.AddProduct("Наушники", 4500m);
    shop.AddProduct("Книга C#", 1500m);
}

Console.WriteLine("Каталог (catalog.db):");
foreach (var p in shop.GetProducts())
    Console.WriteLine($"  {p.Id}. {p.Name} — {p.Price} руб.");

var o1 = shop.PlaceOrder("Иванов", 1, 1);
var o2 = shop.PlaceOrder("Петров", 3, 2);
Console.WriteLine($"Создан заказ #{o1.Id} на сумму {o1.Total} руб.");
Console.WriteLine($"Создан заказ #{o2.Id} на сумму {o2.Total} руб.");

Console.WriteLine("\nЗаказы Иванова (orders.db):");
foreach (var o in shop.GetOrders("Иванов"))
    Console.WriteLine($"  #{o.Id} {o.ProductName} x{o.Quantity} = {o.Total} руб.");