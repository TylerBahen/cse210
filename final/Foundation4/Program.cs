using System;
using Activities;
using Runnings;
using Bikings;
using Swimmings;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> activities = [
            new Running("11/1/26",41,6.05),
            new Biking("10/20/24",30,24),
            new Swimming("8/5/26",13,10)
        ];
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}