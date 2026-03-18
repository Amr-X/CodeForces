using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        string directions = Console.ReadLine();
        int[] nums = [.. Console.ReadLine().Split().Select(int.Parse)]; // Don't know [.. ] this syntax yet
        int min = int.MaxValue;

        for (int i = 0; i < directions.Length; i++)
        {
            // Looking for R -> Then <- L
            if (directions[i] == 'R' && i + 1 < directions.Length && directions[i + 1] == 'L')
            {
                min = int.Min((nums[i + 1] - nums[i]) / 2, min);
            }
        }
        Console.WriteLine(min == int.MaxValue ? -1 : min);
    }
}
