namespace Decorator;

// Абстрактный класс: общие методы системы доставки
public abstract class DeliverySystem
{
    public abstract string Name { get; }
    public abstract decimal CalculateCost(Order order);
    public abstract int GetDeliveryDays();
    public abstract string Deliver(Order order);
}