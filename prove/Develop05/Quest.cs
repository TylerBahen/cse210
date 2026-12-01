using System.Security.Cryptography.X509Certificates;

namespace Quests;

public abstract class Quest
{
    protected string _name;
    protected int _points;
    protected int _completed;
    public Quest(string name, int points, int completed = 0)
    {
        _name = name;
        _points = points;
        _completed = completed;
    }
    public abstract int Complete();
    public abstract void Display();
    public abstract string Export();
}

public class Eternal : Quest
{
    public Eternal(string name, int points, int completed = 0) : base(name, points,completed)
    {
        //
    }
    public override int Complete()
    {
        _completed++;
        Console.WriteLine($"You fulfilled your goal and gained {_points} points!");
        return _points;
    }
    public override void Display()
    {
        Console.WriteLine($"[{_completed}] Eternal Quest: {_name}");
    }
    public override string Export()
    {
        return $"E|{_name}|{_points}|{_completed}";
    }
}

public class Simple : Quest
{
    public Simple(string name, int points, int completed = 0) : base(name, points, completed)
    {
        //
    }
    public override int Complete()
    {
        if (_completed == 0)
        {
            _completed = 1;
            Console.WriteLine($"You completed your goal! You gained {_points} points!");
            return _points;
        }
        else
        {
            Console.WriteLine("You have already fully completed this goal!");
            return 0;
        }
    }
    public override void Display()
    {
        string mark = " ";
        if (_completed != 0)
        {
            mark = "X";
        }
        Console.WriteLine($"[{mark}] Task Quest: {_name}");
    }
    public override string Export()
    {
        return $"S|{_name}|{_points}|{_completed}";
    }
}

public class Checklist : Quest
{
    private int _goal;
    private int _subPoints;
    public Checklist(string name, int points, int completed = 0, int subPoints = 0, int goal = 1) : base(name, points, completed)
    {
        _goal = goal;
        _subPoints = subPoints;
    }
    public override int Complete()
    {
        if (_completed < _goal)
        {
            _completed++;
            if (_completed == _goal)
            {
                Console.WriteLine($"You fully completed your goal! You gained {_points} points!");
                return _points;
            }
            else
            {
                Console.WriteLine($"You are one step closer to fully completing your goal! You gained {_subPoints} points!");
                return _subPoints;
            }
        } else
        {
            Console.WriteLine("You have already fully completed this goal!");
            return 0;
        }
    }
    public override void Display()
    {
        Console.WriteLine($"[{_completed}/{_goal}] Checklist Quest: {_name}");
    }
    public override string Export()
    {
        return $"C|{_name}|{_points}|{_completed},{_subPoints},{_goal}";
    }
}