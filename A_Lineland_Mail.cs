using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var cities = Console.ReadLine().Split().Select(int.Parse).ToArray();
        for (int i = 0; i < cities.Length; i++)
        {
            int current = cities[i];
            int min = int.Min(
                (i > 0) ? (current - cities[i - 1]) : int.MaxValue,
                (i < cities.Length - 1) ? (cities[i + 1] - current) : int.MaxValue
            );
            int max = int.Max(
                (i > 0) ? (current - cities[0]) : int.MinValue,
                (i < cities.Length - 1) ? (cities[cities.Length - 1] - current) : int.MinValue
            );
            Console.WriteLine(min + " " + max);
        }
    }
}
