namespace Gatherings;
using Addresses;
using Events;

public class Gathering : Event
{
    private string _weather;
    public Gathering(string title, string desc, string date, string time, Address address, string weather) : base(title, desc, date, time, address)
    {
        _weather = weather;
    }
    public override string GetFullDetails()
    {
        return $"{_title}\n{_time} {_date}\nShould be {_weather}\n{_desc}\n{_address.GetAddress()}";
    }
    public override string GetShortDetails()
    {
        return $"Gathering\n{_title}\n{_date}";
    }
}