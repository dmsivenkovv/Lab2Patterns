namespace Adapter;

public enum RoadSurface { Asphalt, Dirt, Mountain }

// Интерфейс «Дорога»
public interface IRoad
{
    string Name { get; }
    double LengthKm { get; }
    RoadSurface Surface { get; }
}

public class Road : IRoad
{
    public string Name { get; }
    public double LengthKm { get; }
    public RoadSurface Surface { get; }

    public Road(string name, double lengthKm, RoadSurface surface)
    {
        Name = name;
        LengthKm = lengthKm;
        Surface = surface;
    }
}

// Абстракция «Транспорт» с методом «Ехать», принимающим «Дорогу»
public abstract class Transport
{
    public abstract string Name { get; }
    public abstract void Drive(IRoad road);
}

// «Машина» — наследует Транспорт
public class Car : Transport
{
    public override string Name { get; }

    public Car(string name) => Name = name;

    public override void Drive(IRoad road)
    {
        if (road.Surface == RoadSurface.Mountain)
        {
            Console.WriteLine($"{Name}: не может ехать по '{road.Name}' (горная тропа)");
            return;
        }
        Console.WriteLine($"{Name} едет по '{road.Name}' ({road.LengthKm} км)");
    }
}