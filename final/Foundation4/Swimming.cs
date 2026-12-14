namespace Swimmings;
using Activities;

public class Swimming : Activity
{
    private double _laps;
    public Swimming(string date, double duration, double laps) : base("Swimming", date, duration)
    {
        _laps = laps;
    }
    public override double GetDistance()
    {
        return _laps*50/1000;
    }
    public override double GetSpeed()
    {
        return GetDistance()/_duration*60;
    }
    public override double GetPace()
    {
        return _duration/GetDistance();
    }
}