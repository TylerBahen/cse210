namespace Videos;
using System;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using comments;

public class Video
{
    private Random random = new Random();
    private string _title;
    private string _author;
    private int _length;
    private List<Comment> _comments = new List<Comment>();
    private List<int> _TOIs = new List<int>();
    public Video()
    {
        _length = random.Next(10,500);
        _title = GenerateTitle();
        _author = GenerateChannelName();
        int comCount = random.Next(3,6);
        for (int i = 0; i < comCount; i++)
        {
            AddComment();
        }
    }
    public void Display()
    {
        Console.WriteLine($"\n{_title}\n{_author} - {_length/60}:{_length%60:D2}");
    }
    public void DisplayComments()
    {
        foreach (Comment comment in _comments)
        {
            comment.Display();
        }
    }
    public int CountComments()
    {
        return _comments.Count;
    }




    public void AddComment()
    {
        List<string> comments = [
            "Who is watching this in the big 26",
            "I showed this to my grandma and she won't stop talking about it",
            "My favorite part was when he said it's morbin time",
            "YouTube really recommended this to me at 3:00am and I watched the whole thing",
            "Bro really woke up and chose violence today",
            "Can we appreciate how much effort goes into these videos without asking for anything in return",
            "I'm early!! Pin me before this blows up",
            "The cameraman never dies",
            "10/10 video, would recommend to my worst enemy",
            "I don't know what I expected when I clicked on this, but it wasn't that",
            "This changed my life. Not for the better, just changed it.",
            "Why is nobody talking about the [timestamp] mark??",
            "My FBI agent watching me click on this at 2am...",
            "First",
            "I paused my anime for this and honestly worth it",
            "Bro's intrusive thoughts won immediately",
            "Still a better love story than Twilight",
            "Imagine explaining this video to a Victorian peasant",
            "I feel like I just watched something illegal",
            "Petition to make this the new national anthem",
            "My last two brain cells watching this at 1.5x speed",
            "Unsubscribed, resubscribed, liked, and reported for emotional damage",
            "Legend says he's still going to this day",
            "This goes unnecessarily hard",
            "I have several questions and none of them are getting answered",
            "Mom come pick me up I'm scared",
            "The editing on this deserves an Oscar",
            "POV: You procrastinated on your homework and ended up here",
            "[timestamp] the calm before the storm",
            "Ball knowers like this comment",
            "Why is the camera so grainy?",
            "Look at the quality of those shots! My favorite was the slo-mo at [timestamp]",
            "This guy knows ball",
            "Bro really peaked at [timestamp] and kept going",
            "Replay button at [timestamp] is fighting for its life",
            "[timestamp] had me crying laughing",
            "Skip to [timestamp] if you want to lose brain cells immediately",
            "The pure chaos at [timestamp] needs to be studied in a lab",
            "My soul left my body at [timestamp]",
            "Can we all agree [timestamp] is peak cinema?",
            "I paused at [timestamp] and stared at my wall for 5 minutes",
            "[timestamp] is the exact moment everything went wrong",
            "Watch his face at [timestamp]! Like, bruh.",
            "YouTube algorithm brought me here solely for [timestamp]",
            "Bro, what even is [timestamp]",
            "[timestamp]...like really??",
            "Nahhh [timestamp] is actually just wild"
        ];
        string comment = comments[random.Next(comments.Count)];
        comment = comment.Replace("[timestamp]",GetRealStamp());
        _comments.Add(new Comment(comment, GenerateChannelName()));
    }




    //MadLib Logic
    private string GenerateChannelName()
    {
        List<string> prefixes = [
            "Mr",
            "Ultra",
            "Hyper",
            "Real",
            "Official",
            "Dark",
            "Captain",
            "Chef",
            "Agent",
            "Dr",
            "Lil",
            "Big",
            "The",
            "Not",
            "Actual"
        ];

        List<string> cores = [
            "BeastMode",
            "Toothpick",
            "Lambo",
            "Walmart",
            "Chaos",
            "Slop",
            "Duck",
            "Gamer",
            "Vlogs",
            "Stunts",
            "Manhunt",
            "DeepFry",
            "Algorithm",
            "Clickbait",
            "Nugget",
            "Blox",
            "Craft",
            "Joe",
            "John"
        ];

        List<string> suffixes = [
            "",
            "",
            "",
            "TV",
            "HD",
            "Official",
            "Live",
            "Clips",
            "Shorts",
            "247",
            "YT",
            "Studios"
        ];

        string prefix = prefixes[random.Next(prefixes.Count)];
        string core = cores[random.Next(cores.Count)];
        string suffix = suffixes[random.Next(suffixes.Count)];

        return $"{prefix}{core}{suffix}";
    }
    private string GenerateTitle()
    {
        List<string> templates = [
            "I [activity] FOR $[number]!!!",
            "I [activity] IN [place]!!",
            "I [direct action] [number] [items]!!!",
            "I PUT [number] [items] IN [place]!!!",
            "I FLEW TO [place] AND [activity]!!",
            "I [direct action] [place]!!",
            "I [activity] IN [place] AND [direct action] [number] [items]!!!!!",
            "[number] [items] VS [place]!!!",
            "I [direct action] [number] [items] INSIDE [place]!!!!",
            "I [activity] USING ONLY [items]!!",
            "$[number] IN [items] OR A TRIP TO [place]!!!",
            "Tutorial: How to code in C#",
            "How to Make Scrambled Eggs (Easy Beginner Recipe)",
            "10 Ways You Can Change Your Life for the Better",
            "How To Make $[number]/Month With No Experience"
        ];
        List<string> activities = [
            "WENT FISHING",
            "HAD A MANHUNT",
            "PROPOSED TO MY GIRLFRIEND",
            "GOT ARRESTED",
            "SURVIVED 24 HOURS"
        ];
        List<string> places = [
            "A WALMART",
            "A BANK",
            "THE OCEAN",
            "JAPAN",
            "AREA 51"
        ];
        List<string> actions = [
            "BOUGHT",
            "ATE",
            "MADE",
            "RAN A TRAIN THROUGH",
            "DEEP FRIED"
        ];
        List<string> items = [
            "CHICKEN WINGS",
            "LAMBORGHINIS",
            "POTATOES",
            "MYSTERY BOXES",
            "RUBBER DUCKS"
        ];

        int leadDigitBool = random.Next(2);
        int leadDigit = 1;
        if (leadDigitBool == 0){
            leadDigit = 5;
        }
        int zeroCount = random.Next(1, 7);
        long rawNumber = leadDigit * (long)Math.Pow(10, zeroCount);
        string number = rawNumber.ToString("N0");

        string title = templates[random.Next(templates.Count)];

        title = title.Replace("[activity]", activities[random.Next(activities.Count)]);
        title = title.Replace("[place]", places[random.Next(places.Count)]);
        title = title.Replace("[direct action]", actions[random.Next(actions.Count)]);
        title = title.Replace("[number]", number);
        title = title.Replace("[items]", items[random.Next(items.Count)]);

        return title;
    }
    private string GetRealStamp()
    {
        int roll = random.Next(0,_TOIs.Count+1)-1;
        int select = 0;
        if (roll==-1){
            select = random.Next(2,_length-5);
            _TOIs.Add(select);
        }
        else
        {
            select = _TOIs[roll];
        }
        return $"{select/60}:{select%60:D2}";
    }
}