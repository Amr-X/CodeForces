using System;

public class Program
{
    public static void Main(string[] args)
    {
        long[] input = Console.ReadLine().Split().Select(long.Parse).ToArray();
        long n = input[0];
        long k = input[1];

        long OddEndIndex = (n + 1) / 2;
        long result = 0;
        // Magic math that wasted my time for about half an hour
        if (k <= OddEndIndex)
            result = 1 + (2 * (k - 1));
        else
            result = 2 + (2 * (k - OddEndIndex - 1));

        Console.WriteLine(result);
    }
}
