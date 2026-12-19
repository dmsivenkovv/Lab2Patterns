namespace Decorator;

// Базовый декоратор: делегирует все методы обернутой системе доставки
public abstract class DeliveryDecorator : DeliverySystem
{
    protected readonly DeliverySystem Inner;

    protected DeliveryDecorator(DeliverySystem inner) => Inner = inner;

    public override string Name => Inner.Name;
    public override decimal CalculateCost(Order order) => Inner.CalculateCost(order);
    public override int GetDeliveryDays() => Inner.GetDeliveryDays();
    public override string Deliver(Order order) => Inner.Deliver(order);
}

// Конкретный декоратор: добавляет экспресс-доставку к любому способу доставки
public class ExpressDeliveryDecorator : DeliveryDecorator
{
    private readonly ExpressDeliverySystem _express;

    public ExpressDeliveryDecorator(DeliverySystem inner, ExpressDeliverySystem express)
        : base(inner) => _express = express;

    public override string Name => $"{Inner.Name} + экспресс";

    public override decimal CalculateCost(Order order) =>
        Inner.CalculateCost(order) + _express.CalculateSurcharge(order);

    public override int GetDeliveryDays() => _express.GetDeliveryDays();

    public override string Deliver(Order order) => $"[ЭКСПРЕСС] {Inner.Deliver(order)}";

    // Новые методы, добавленные декоратором
    public string GetTrackingStatus(string trackingNumber) => _express.GetTrackingStatus(trackingNumber);

    public decimal GetExpressCost(Order order) => _express.CalculateCost(order);
}