// For my extra creativity, I both added a leveling system, as well as I keep track of the totals on your eternal goals, which was not in the requirements

using System;
using System.ComponentModel.DataAnnotations;
using System.Data.Common;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using Players;
using Quests;

class Program
{
    static void Main(string[] args)
    {
        bool starting = true;
        string selection = "";
        while (starting)
        {
            Console.WriteLine("Welcome!\n1. Load Game\n2. New Game");
            selection = Console.ReadLine();
            if (selection=="1" || selection == "2")
            {
                starting = false;
            }
        }
        string[] saveData = [];
        if (selection=="1"){
            try
            {
                saveData = File.ReadAllLines("savedata.txt");
            }
            catch
            {
                selection = "2";
                Console.WriteLine("No save data found.");
            }
        }
        if (selection == "2")
        {
            saveData = ["P|0|1"];
        }
        Player player = new Player();
        List<Quest> quests = new List<Quest>();
        foreach (string rawData in saveData) {
            string[] data = rawData.Split("|");
            if (data[0] == "P")
            {
                player = new Player(int.Parse(data[1]),int.Parse(data[2]));
            }
            if (data[0] == "S")
            {
                quests.Add(new Simple(data[1],int.Parse(data[2]),int.Parse(data[3])));
            }
            if (data[0] == "E")
            {
                quests.Add(new Eternal(data[1],int.Parse(data[2]),int.Parse(data[3])));
            }
            if (data[0] == "C")
            {
                quests.Add(new Checklist(data[1],int.Parse(data[2]),int.Parse(data[3]),int.Parse(data[4]),int.Parse(data[5])));
            }
        }
        if (selection=="1"){
            Console.WriteLine("Save data loaded!");
        }
        else if (selection == "2")
        {
            Console.WriteLine("New save created!");
        }
        bool playing = true;
        while (playing)
        {
            Console.WriteLine("\nMenu:\n   1. Mark goal\n   2. New goal\n   3. View goals and points\n   4. Save and quit");
            string action = Console.ReadLine();
            Console.WriteLine();
            switch (action)
            {
                case "1":
                    Console.WriteLine("Select a goal to mark:");
                    for (int i = 0; i < quests.Count; i++)
                    {
                        Console.Write($"   {i+1}. ");
                        quests[i].Display();
                    }
                    int id = 0;
                    string increment = Console.ReadLine();
                    Console.WriteLine();
                    if (int.TryParse(increment,out id))
                    {
                        id--;
                        player.gainXP(quests[id].Complete());
                    }
                    break;
                case "2":
                    Console.WriteLine("Would you like to create a\n   1. Task Goal\n   2. Checklist Goal\n   3. Eternal Goal");
                    string type = Console.ReadLine();
                    Console.Write("Name: ");
                    string name = Console.ReadLine();
                    int goal = 0;
                    int subPoints = 0;
                    if (type == "2")
                    {
                        Console.Write("How many times would you like to complete it: ");
                        goal = int.Parse(Console.ReadLine());
                        Console.Write("Points on single increment: ");
                        subPoints = int.Parse(Console.ReadLine());
                    }
                    Console.Write("Points on Completion: ");
                    int points = int.Parse(Console.ReadLine());
                    switch (type)
                    {
                        case "1":
                            quests.Add(new Simple(name, points));
                            break;
                        case "2":
                            quests.Add(new Checklist(name, points, 0, subPoints, goal));
                            break;
                        case "3":
                            quests.Add(new Eternal(name, points));
                            break;
                    }
                    Console.WriteLine("Goal created!");
                    break;
                case "3":
                    player.Display();
                    for (int i = 0; i < quests.Count; i++)
                    {
                        quests[i].Display();
                    }
                    break;
                case "4":
                    using (StreamWriter outputFile = new StreamWriter("savedata.txt"))
                    {
                        foreach (Quest quest in quests)
                        {
                            outputFile.WriteLine(quest.Export());
                        }
                        outputFile.WriteLine(player.Export());
                    }
                    playing = false;
                    break;
            }
        }
    }
}