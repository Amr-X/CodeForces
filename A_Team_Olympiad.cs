using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
        var bucket = new List<int>[3] { [], [], [] };
        for (int i = 0; i < arr.Length; i++)
        {
            bucket[arr[i] - 1].Add(i + 1);
        }
        int teamNum = bucket.Min(l => l.Count);
        Console.WriteLine(teamNum);
        for (int i = 0; i < teamNum; i++)
        {
            for (int j = 0; j < bucket.Length; j++)
            {
                Console.Write($"{bucket[j][i]} ");
            }
            Console.WriteLine();
        }
    }
}
