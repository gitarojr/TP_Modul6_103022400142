using TP_MODUL6_103022400142;

class Program
{
    static void Main(string[] args)
    {
        SayaMusicTrack lagu1 = new SayaMusicTrack("Lagu A");

        lagu1.IncreasePlayCount(5);
        lagu1.PrintTrackDetails();
    }
}