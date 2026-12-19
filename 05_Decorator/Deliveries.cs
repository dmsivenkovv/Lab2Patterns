namespace Decorator;

// Курьерская доставка
public class CourierDelivery : DeliverySystem
{
    public override string Name => "Курьерская доставка";
    public override decimal CalculateCost(Order order) => 300m + (decimal)order.WeightKg * 20m;
    public override int GetDeliveryDays() => 2;
    public override string Deliver(Order order) => $"Курьер везет заказ #{order.Id} по адресу: {order.Address}";
}

// Почтовая доставка
public class PostDelivery : DeliverySystem
{
    public override string Name => "Почтовая доставка";
    public override decimal CalculateCost(Order order) => 150m + (decimal)order.WeightKg * 10m;
    public override int GetDeliveryDays() => 7;
    public override string Deliver(Order order) => $"Заказ #{order.Id} отправлен почтой в отделение ({order.City})";
}

// Самовывоз
public class PickupDelivery : DeliverySystem
{
    public override string Name => "Самовывоз";
    public override decimal CalculateCost(Order order) => 0m;
    public override int GetDeliveryDays() => 3;
    public override string Deliver(Order order) => $"Заказ #{order.Id} готов к самовывозу";
}