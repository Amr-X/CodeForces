using System;
using System.Security.Cryptography.X509Certificates;

public class Program
{
    public static void Main(string[] args)
    {
        Console.ReadLine();
        var config = Console.ReadLine().Split().Select(int.Parse).ToList();

        // Manual Simulation - O(N^2)
        // for (int i = config.Count - 2; i >= 0; i--)
        // {
        //     for (int j = i; j < config.Count - 1 && config[j] > config[j + 1]; j++)
        //     {
        //         int sub = config[j] - config[j + 1];
        //         config[j] -= sub;
        //         config[j + 1] += sub;
        //     }
        // }
        config.Sort();
        config.ForEach(i => Console.Write($"{i} "));
    }
}
