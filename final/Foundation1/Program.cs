using System;
using Videos;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("\nWelcome to the YouTube Slop Scroller!\nHow many videos would you like to see?");
        int videoCount = int.Parse(Console.ReadLine());
        List<Video> videos = new List<Video>();
        for (int i = 0; i<videoCount; i++)
        {
            Video video = new Video();
            videos.Add(video);
        }
        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine($"Comments:{video.CountComments()}");
            video.DisplayComments();
        }
    }
}