namespace Adapter;

// Adapter: приводит «Осла с седлом» к интерфейсу «Транспорт»
public class DonkeyTransportAdapter : Transport
{
    private readonly Donkey _donkey;
    private readonly Saddle _saddle;

    public DonkeyTransportAdapter(Donkey donkey, Saddle saddle)
    {
        _donkey = donkey;
        _saddle = saddle;
    }

    public override string Name => $"Осёл {_donkey.Name} с седлом";

    public override void Drive(IRoad road) => _saddle.Ride(_donkey, road);
}