namespace Adapter;

// «Осёл» — не является Транспортом, его методы: только «Кушать»
public class Donkey
{
    public string Name { get; }
    public double WeightKg { get; }

    public Donkey(string name, double weightKg = 150)
    {
        Name = name;
        WeightKg = weightKg;
    }

    public void Eat() => Console.WriteLine($"{Name} кушает овёс");
}

// «Седло» — даёт ослу способность передвигаться (свойство «ехать»)
public class Saddle
{
    public int MaxLoadKg { get; }
    public double SpeedKmh { get; }

    public Saddle(int maxLoadKg, double speedKmh)
    {
        MaxLoadKg = maxLoadKg;
        SpeedKmh = speedKmh;
    }

    public void Ride(Donkey donkey, IRoad road) =>
        Console.WriteLine($"{donkey.Name} под седлом (до {MaxLoadKg} кг, {SpeedKmh} км/ч) едет по '{road.Name}' ({road.LengthKm} км)");
}