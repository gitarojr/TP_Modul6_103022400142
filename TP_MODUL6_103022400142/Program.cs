using TP_MODUL6_103022400142;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            SayaMusicTrack lagu = new SayaMusicTrack("Lagu Testing");

            for (int i = 0; i < 100; i++)
            {
                lagu.IncreasePlayCount(10000000);
            }

            lagu.PrintTrackDetails();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}