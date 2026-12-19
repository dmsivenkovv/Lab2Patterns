# Decorator

- `DeliverySystem` (абстрактный класс) задает общие методы: `CalculateCost`, `GetDeliveryDays`, `Deliver`.
- `CourierDelivery`, `PostDelivery`, `PickupDelivery` реализуют обычные способы доставки.
- `ExpressDeliverySystem` наследует `DeliverySystem`, имеет собственные методы `GetTrackingStatus` и `CalculateSurcharge` и использует `ICourierApi` (заглушка API курьерской службы).
- `DeliveryDecorator` оборачивает любую `DeliverySystem` и делегирует вызовы.
- `ExpressDeliveryDecorator` добавляет экспресс-доставку и новые методы без изменения исходных классов.