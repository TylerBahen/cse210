namespace Activities;

public abstract class Activity
{
    protected string _date;
    protected double _duration;
    protected string _activityType;
    public Activity(string type, string date, double duration)
    {
        _activityType = type;
        _duration = duration;
        _date = date;
    }
    public abstract double GetDistance();
    public abstract double GetSpeed();
    public abstract double GetPace();
    public virtual string GetSummary()
    {
        return $"{_date} {_activityType} ({_duration:0} min) - Distance {GetDistance():0.00}km, Speed {GetSpeed():0.00}kmph, Pace {GetPace():0.00} min/km";
    }
}