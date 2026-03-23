using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int l = input[1];
        var lanterns = Console.ReadLine().Split().Select(int.Parse).ToArray();

        // Here is the logic - Not very good - But i think get's the job done
        Array.Sort(lanterns);

        int maxDistance = 0;
        for (int i = 0; i < lanterns.Length - 1; i++)
            maxDistance = int.Max(maxDistance, lanterns[i + 1] - lanterns[i]);

        // Edges Also
        double result = (double)maxDistance / 2;
        if (lanterns[0] > result)
            result = lanterns[0];
        if (l - lanterns[^1] > result)
            result = l - lanterns[^1];

        Console.WriteLine(result);
    }
}
