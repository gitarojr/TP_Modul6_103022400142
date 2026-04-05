using System;

class SayaMusicTrack
{
    private int id;
    private int playCount;
    private string title;

    public SayaMusicTrack(string title)
    {
        // PRECONDITION
        if (title == null)
            throw new ArgumentNullException("Title tidak boleh null");

        if (title.Length > 100)
            throw new ArgumentException("Title maksimal 100 karakter");

        Random rand = new Random();
        this.id = rand.Next(10000, 99999);
        this.title = title;
        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        // PRECONDITION
        if (count > 10000000)
            throw new ArgumentException("Penambahan play count maksimal 10.000.000");

        try
        {
            checked
            {
                playCount += count;
            }
        }
        catch (OverflowException)
        {
            Console.WriteLine("Terjadi overflow!");
        }
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine($"ID: {id}");
        Console.WriteLine($"Title: {title}");
        Console.WriteLine($"Play Count: {playCount}");
    }
}