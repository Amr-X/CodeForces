using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int threshold = arr[input[1] - 1];
        int count = arr.Count(i => i > 0 && i >= threshold);
        Console.WriteLine(count);
    }
}
