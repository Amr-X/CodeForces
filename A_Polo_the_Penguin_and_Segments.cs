using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int k = input[1];

        int x = 0;
        while (n-- > 0)
        {
            var pair = Console.ReadLine().Split().Select(int.Parse).ToArray();
            x += pair[1] - pair[0] + 1;
        }
        // The way I figure these formulas are just funny
        Console.WriteLine((k - x % k) % k);

        // it's one submission not two
        // ofc I forgot to save the file
    }
}
