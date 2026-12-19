using Bridge;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Абстракции и реализации комбинируются независимо друг от друга
var consoleOrders = new OrderLogger(new ConsoleLogWriter());
var fileUsers     = new UserLogger(new FileLogWriter("logs/shop.log"));
var dbOrders      = new OrderLogger(new DatabaseLogWriter());

consoleOrders.OrderCreated(1, 36060m);
consoleOrders.OrderCancelled(2, "оплата не получена");

fileUsers.LoggedIn("ivanov");
fileUsers.LoginFailed("hacker");

dbOrders.OrderCreated(3, 1200m);

Console.WriteLine("Логи пользователей записаны в logs/shop.log");