using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();

        var map = new Dictionary<int, int>();
        foreach (var n in arr)
        {
            if (map.ContainsKey(n))
                map[n]++; // You can check while you can instead of looping again and getting the max
            else
                map[n] = 1;
        }
        var maxPair = map.MaxBy(p => p.Value);
        Console.WriteLine(maxPair.Value > (arr.Length + 1) / 2 ? "NO" : "YES");
    }
}
