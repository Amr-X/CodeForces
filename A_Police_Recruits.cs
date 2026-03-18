using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var input = Console.ReadLine().Split().Select(int.Parse);
        int Pr = 0;
        int crimes = 0;
        foreach (int num in input)
        {
            if (num >= 0)
                Pr += num;
            else
            {
                if (Pr > 0)
                    Pr--;
                else
                    crimes++;
            }
        }
        Console.WriteLine(crimes);
    }
}
