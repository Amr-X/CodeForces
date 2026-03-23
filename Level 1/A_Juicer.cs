using System;
using Microsoft.VisualBasic;

public class Program
{
    public static void Main(string[] args)
    {
        var input1 = Console.ReadLine().Split().Select(int.Parse).ToArray();
        var oranges = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int orangesNum = input1[0];
        int maxSize = input1[1];
        int cap = input1[2];

        int emptyCount = 0;
        int waste = 0;
        foreach (var orange in oranges)
        {
            if (orange <= maxSize)
            {
                waste += orange;
                if (waste > cap)
                {
                    waste = 0;
                    emptyCount++;
                }
            }
        }
        Console.WriteLine(emptyCount);
    }
}
