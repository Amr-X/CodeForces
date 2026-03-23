using System;
using System.Text.Json.Serialization.Metadata;

public class Program
{
    public static void Main(string[] args)
    {
        int[] input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int k = input[1];

        var numbers = Console.ReadLine().Split().Select(int.Parse).ToArray();
        for (int i = 1; i < numbers.Length && k > 0; i += 2)
        {
            if (numbers[i] - numbers[i - 1] <= 1 || numbers[i] - numbers[i + 1] <= 1)
                continue;
            numbers[i]--;
            k--;
        }
        Array.ForEach(numbers, (n) => Console.Write(n + " "));
    }
}
