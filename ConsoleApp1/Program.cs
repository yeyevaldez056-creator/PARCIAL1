using System;

public class Program
{
    public static void Main()
    {
        Perro oscar = new Perro("oscar");

        oscar.Comer();
        oscar.Dormir();
        oscar.HacerSonido();

        Console.ReadKey();
    }
}
