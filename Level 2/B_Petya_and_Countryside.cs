using System;
using System.Reflection.Metadata;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int[] crops = Console.ReadLine().Split().Select(int.Parse).ToArray();
        // To avoid recomputing
        bool[] waterCovered = new bool[crops.Length]; // All false
        int max = int.MinValue;

        for (int i = 0; i < crops.Length; i++)
        {
            if (waterCovered[i])
                continue;

            int count = 1;
            waterCovered[i] = true;
            for (int j = i; j + 1 < crops.Length && crops[j + 1] <= crops[j]; j++)
            {
                count++;
                waterCovered[j + 1] = true;
            }
            for (int k = i; k - 1 >= 0 && crops[k - 1] <= crops[k]; k--)
            {
                count++;
                waterCovered[k - 1] = true;
            }
            max = int.Max(max, count);
        }
        Console.WriteLine(max);
    }
}
