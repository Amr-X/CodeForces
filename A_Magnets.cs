using System;

public class Program
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int count = 0;
        char endSide = '\0';
        while (n-- > 0)
        {
            var Magnet = Console.ReadLine();
            char firstSide = Magnet[0];
            if (endSide == firstSide) // Works for first endSide of 0 - Different pole
                count++;
            endSide = Magnet[1];
        }
        Console.WriteLine(count + 1);
    }
}
