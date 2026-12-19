using Facade.Data;
using Microsoft.EntityFrameworkCore;

namespace Facade;

// Facade: единая точка доступа к двум базам.
// Клиент не знает, какой контекст и какая БД используются.
public class ShopDataGateway : IDisposable
{
    private readonly CatalogDbContext _catalog;
    private readonly OrdersDbContext _orders;

    public ShopDataGateway(string catalogDbPath = "catalog.db", string ordersDbPath = "orders.db")
    {
        _catalog = new CatalogDbContext(
            new DbContextOptionsBuilder<CatalogDbContext>()
                .UseSqlite($"Data Source={catalogDbPath}").Options);

        _orders = new OrdersDbContext(
            new DbContextOptionsBuilder<OrdersDbContext>()
                .UseSqlite($"Data Source={ordersDbPath}").Options);

        _catalog.Database.EnsureCreated();
        _orders.Database.EnsureCreated();
    }

    public Product AddProduct(string name, decimal price)
    {
        var product = new Product { Name = name, Price = price };
        _catalog.Products.Add(product);
        _catalog.SaveChanges();
        return product;
    }

    public List<Product> GetProducts() =>
        _catalog.Products.AsNoTracking().OrderBy(p => p.Id).ToList();

    // Оформление заказа: читает из каталога, пишет в заказы
    public CustomerOrder PlaceOrder(string customer, int productId, int quantity)
    {
        var product = _catalog.Products.AsNoTracking().FirstOrDefault(p => p.Id == productId)
            ?? throw new InvalidOperationException($"Товар с Id={productId} не найден");

        var order = new CustomerOrder
        {
            Customer = customer,
            ProductName = product.Name,
            Quantity = quantity,
            Total = product.Price * quantity,
            CreatedAt = DateTime.Now
        };

        _orders.Orders.Add(order);
        _orders.SaveChanges();
        return order;
    }

    public List<CustomerOrder> GetOrders(string? customer = null)
    {
        IQueryable<CustomerOrder> query = _orders.Orders.AsNoTracking();
        if (!string.IsNullOrEmpty(customer))
            query = query.Where(o => o.Customer == customer);

        return query.OrderBy(o => o.Id).ToList();
    }

    public void Dispose()
    {
        _catalog.Dispose();
        _orders.Dispose();
    }
}