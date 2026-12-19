using Composite;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Простые продукты
var phone      = new Product("Смартфон", 25000m);
var cover      = new Product("Чехол", 990m);
var cable      = new Product("Кабель USB-C", 390m);
var headphones = new Product("Наушники", 4500m);

// Маленькие коробки
var phoneBox       = new Box("Коробка для телефона", 150m).Add(phone).Add(cover);
var accessoriesBox = new Box("Коробка аксессуаров", 80m).Add(cable).Add(headphones);

// Большая коробка с вложенными коробками
var giftBox = new Box("Подарочная коробка", 300m)
    .Add(phoneBox)
    .Add(accessoriesBox)
    .Add(new Product("Открытка", 50m));

// Заказ: простой продукт без упаковки + коробки
var order = new Order(1)
    .Add(new Product("Футболка (без упаковки)", 1200m))
    .Add(giftBox)
    .Add(new Box("Коробка с книгами", 100m)
            .Add(new Product("Книга C#", 1500m))
            .Add(new Product("Книга паттернов", 1800m)));

order.Print();