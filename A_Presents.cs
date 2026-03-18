using System;
using System.Reflection.Metadata;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int[] from = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int[] to = new int[t + 1];

        for (int i = 1; i < from.Length + 1; i++)
        {
            to[from[i - 1]] = i;
        }
        for (int i = 1; i < to.Length; i++)
        {
            Console.Write(to[i] + " ");
        }
    }
}
