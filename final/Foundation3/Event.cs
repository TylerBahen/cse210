namespace Events;
using Addresses;

public abstract class Event
{
    protected string _title;
    protected string _desc;
    protected string _date;
    protected string _time;
    protected Address _address;
    public Event(string title, string desc, string date, string time, Address address)
    {
        _title = title;
        _desc = desc;
        _date = date;
        _time = time;
        _address = address;
    }
    public string GetStandardDetails()
    {
        return $"{_title}\n{_time} {_date}\n{_desc}\n{_address.GetAddress()}";
    }
    public abstract string GetFullDetails();
    public abstract string GetShortDetails();
}