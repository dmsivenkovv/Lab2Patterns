namespace Decorator;

// Интерфейс API курьерской службы
public interface ICourierApi
{
    decimal CalculateCost(double weightKg, string city, bool express);
    string CreateShipment(Order order);
    string GetStatus(string trackingNumber);
}

// Заглушка API курьерской службы (вместо реальных HTTP-запросов)
public class CourierApiStub : ICourierApi
{
    public decimal CalculateCost(double weightKg, string city, bool express)
    {
        // TODO: заменить на реальный вызов API курьерской службы
        decimal baseCost = 350m + (decimal)weightKg * 25m;
        return express ? baseCost * 1.5m : baseCost;
    }

    public string CreateShipment(Order order) => $"EXP-{order.Id:D6}";

    public string GetStatus(string trackingNumber) => "IN_TRANSIT (заглушка API)";
}

// Потомок абстрактного класса: экспресс-доставка за несколько дней
public class ExpressDeliverySystem : DeliverySystem
{
    private readonly ICourierApi _api;

    public ExpressDeliverySystem(ICourierApi api) => _api = api;

    public override string Name => "Экспресс-доставка";

    public override decimal CalculateCost(Order order) =>
        _api.CalculateCost(order.WeightKg, order.City, express: true);

    public override int GetDeliveryDays() => 2; // 1–3 дня, берем среднее

    public override string Deliver(Order order)
    {
        string tracking = _api.CreateShipment(order);
        return $"Экспресс-отправление создано, трек-номер: {tracking}";
    }

    // Собственные методы экспресс-доставки
    public string GetTrackingStatus(string trackingNumber) => _api.GetStatus(trackingNumber);

    // Доплата за экспресс относительно обычной отправки
    public decimal CalculateSurcharge(Order order) =>
        _api.CalculateCost(order.WeightKg, order.City, express: true)
        - _api.CalculateCost(order.WeightKg, order.City, express: false);
}