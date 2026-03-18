using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int[] input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        Array.Sort(input);
        // Console.WriteLine(int.Max(input.Length - 2, 0)); Won't work with duplicates 11 11 11 11 11
        int count = 0;
        for (int i = 1; i < input.Length - 1; i++)
        {
            int steward = input[i];
            if (input[0] < steward && steward < input[^1])
                count++;
        }
        Console.WriteLine(count);
    }
}
