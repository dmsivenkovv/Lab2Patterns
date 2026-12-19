# Facade

Два раздельных контекста EF Core работают с разными файлами SQLite:

- `CatalogDbContext` → `catalog.db` (товары)
- `OrdersDbContext` → `orders.db` (заказы)

Класс `ShopDataGateway` скрывает оба контекста. Клиент вызывает `PlaceOrder`, а шлюз сам читает товар из одной БД и сохраняет заказ в другую.