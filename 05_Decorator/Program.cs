using Decorator;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var order = new Order(42, "Иванов И.И.", "Москва", "ул. Ленина, 1", 3.5, 12000m);

var api = new CourierApiStub();
var express = new ExpressDeliverySystem(api);

DeliverySystem courier = new CourierDelivery();
DeliverySystem post = new PostDelivery();
DeliverySystem pickup = new PickupDelivery();

var expressCourier = new ExpressDeliveryDecorator(courier, express);
var expressPost = new ExpressDeliveryDecorator(post, express);

var all = new List<DeliverySystem> { courier, post, pickup, expressCourier, expressPost };

foreach (var ds in all)
{
    Console.WriteLine($"{ds.Name}: {ds.CalculateCost(order):F2} руб., срок {ds.GetDeliveryDays()} дн.");
    Console.WriteLine($"   {ds.Deliver(order)}");
}

Console.WriteLine();
Console.WriteLine($"Статус отправления: {expressCourier.GetTrackingStatus("EXP-000042")}");
Console.WriteLine($"Стоимость экспресса отдельно: {expressCourier.GetExpressCost(order):F2} руб.");