namespace Runnings;
using Activities;

public class Running : Activity
{
    private double _distance;
    public Running(string date, double duration, double distance) : base("Running", date, duration)
    {
        _distance = distance;
    }
    public override double GetDistance()
    {
        return _distance;
    }
    public override double GetSpeed()
    {
        return _distance/_duration*60;
    }
    public override double GetPace()
    {
        return _duration/_distance;
    }
}