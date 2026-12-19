using Adapter;

Console.OutputEncoding = System.Text.Encoding.UTF8;

IRoad[] roads =
{
    new Road("Шоссе М-1", 120, RoadSurface.Asphalt),
    new Road("Грунтовка к деревне", 15, RoadSurface.Dirt),
    new Road("Горная тропа", 5, RoadSurface.Mountain)
};

var car = new Car("Лада");
var donkey = new Donkey("Иа");
var saddle = new Saddle(maxLoadKg: 80, speedKmh: 5);

Transport donkeyTransport = new DonkeyTransportAdapter(donkey, saddle);

List<Transport> transports = new() { car, donkeyTransport };

foreach (var transport in transports)
{
    Console.WriteLine($"--- {transport.Name} ---");
    foreach (var road in roads)
        transport.Drive(road);
}

Console.WriteLine("--- Осёл ---");
donkey.Eat();