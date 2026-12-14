namespace Lectures;
using Addresses;
using Events;

public class Lecture : Event
{
    private string _speaker;
    private int _capacity;
    public Lecture(string title, string desc, string date, string time, Address address, string speaker, int capacity) : base(title, desc, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }
    public override string GetFullDetails()
    {
        return $"{_title}\nBy {_speaker}\n{_time} {_date}\nLimit: {_capacity} Persons\n{_desc}\n{_address.GetAddress()}";
    }
    public override string GetShortDetails()
    {
        return $"Lecture\n{_title}\n{_date}";
    }
}