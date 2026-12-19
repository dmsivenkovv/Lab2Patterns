namespace Facade.Data;

// Сущность из БД каталога (catalog.db)
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

// Сущность из БД заказов (orders.db)
public class CustomerOrder
{
    public int Id { get; set; }
    public string Customer { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; }
}