using System;
using Events;
using Lectures;
using Receptions;
using Gatherings;
using Addresses;

class Program
{
    static void Main(string[] args)
    {
        List<Event> events = [
            new Lecture("How To Find a Job in Today's Market","Come listen to things real employers are looking for and ways to improve your resmue.","4/1/26","12:30pm",new Address("1600 Amphitheatre Pkwy","Mountain Veiw","California"),"Dr. Mike Schmidt",20000),
            new Reception("Jessica's Baby Shower","Join us for the celebration of Jessica's first son!","5/18/05","3:00pm",new Address("1234 Home St","Temecula","California"),"jessica@email.com"),
            new Gathering("17th Annual Turkey-Bowl","Some good old football to celebrate Thanksgiving!","11/25/27","11:00am", new Address("285 S 1st St","Rexburg","Idaho"),"68 degrees and cloudy")
        ];

        foreach (Event currentEvent in events){
            Console.WriteLine(currentEvent.GetShortDetails());
            Console.WriteLine();
            Console.WriteLine(currentEvent.GetStandardDetails());
            Console.WriteLine();
            Console.WriteLine(currentEvent.GetFullDetails());
            Console.WriteLine("\n---------------------------------------\n");
        }
    }
}