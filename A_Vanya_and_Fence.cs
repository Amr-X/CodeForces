using System;

public class Program
{
    public static void Main(string[] args)
    {
        var line = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = line[0];
        int h = line[1];

        var peopleHight = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int count = 0;
        for (int i = 0; i < n; i++)
            count += (peopleHight[i] <= h) ? 1 : 2;

        Console.WriteLine(count);
    }
}
