using System;
namespace Players;

public class Player
{
    private int _points;
    private int _level;
    public Player(int points = 0, int level = 1)
    {
        _points = points;
        _level = level;
    }
    public void gainXP(int points)
    {
        _points+=points;
        checkForLevelUp();
    }
    public void Display()
    {
        Console.WriteLine($"Points: {_points}\nLevel: {_level}\n");
    }
    private void checkForLevelUp()
    {
        while (_points >= ((int)Math.Pow(2, (_level-1)))*100){
            _level++;
            Console.WriteLine($"You leveled up!\nYou are now level {_level}.");
        }
    }
    public string Export()
    {
        return $"P|{_points}|{_level}";
    }
}