using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int m = input[1];
        n = int.Min(n, m);
        m = int.Max(n, m);
        Console.WriteLine((m / 5) * n + (n / 5) * (m % 5));
    }
}
