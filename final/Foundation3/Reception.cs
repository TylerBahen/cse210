namespace Receptions;
using Addresses;
using Events;

public class Reception : Event
{
    private string _RSVP;
    public Reception(string title, string desc, string date, string time, Address address, string RSVP) : base(title, desc, date, time, address)
    {
        _RSVP = RSVP;
    }
    public override string GetFullDetails()
    {
        return $"{_title}\n{_time} {_date}\n{_desc}\n{_address.GetAddress()}\nRSVP @ {_RSVP}";
    }
    public override string GetShortDetails()
    {
        return $"Reception\n{_title}\n{_date}";
    }
}