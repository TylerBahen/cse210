namespace comments;

public class Comment
{
    private string _comment;
    private string _author;
    public Comment(string comment, string author)
    {
        _comment = comment;
        _author = author;
    }
    public void Display()
    {
        Console.WriteLine($"   {_author} - {_comment}");
    }
}