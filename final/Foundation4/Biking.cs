namespace Bikings;
using Activities;

public class Biking : Activity
{
    private double _speed;
    public Biking(string date, double duration, double speed) : base("Biking", date, duration)
    {
        _speed = speed;
    }
    public override double GetDistance()
    {
        return _speed*_duration/60;
    }
    public override double GetSpeed()
    {
        return _speed;
    }
    public override double GetPace()
    {
        return 60/_speed;
    }
}