using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int q = int.Parse(Console.ReadLine());
        var queries = Console.ReadLine().Split().Select(int.Parse);

        // For Faster Algo - Very heavy on queries here
        // 1 < arr[i] < n
        var answers = new int[arr.Length + 1];
        for (int i = 0; i < arr.Length; i++)
            answers[arr[i]] = i;

        long totalV = 0;
        long totalp = 0;

        foreach (var query in queries)
        {
            int idx = answers[query];
            // Vasya
            totalV += idx + 1;
            // Petya
            totalp += arr.Length - idx;
        }

        Console.WriteLine(totalV + " " + totalp);
    }
}
