using Microsoft.EntityFrameworkCore;

namespace Facade.Data;

// Контекст 1: каталог товаров (отдельная БД)
public class CatalogDbContext : DbContext
{
    public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}

// Контекст 2: заказы (другая БД)
public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    public DbSet<CustomerOrder> Orders => Set<CustomerOrder>();
}