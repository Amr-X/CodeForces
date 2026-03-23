using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());

        string stones = Console.ReadLine();
        int count = 0;
        for (var i = 0; i < stones.Length - 1; i++)
        {
            if (stones[i] == stones[i + 1])
                count++;
        }
        Console.WriteLine(count);
    }
}
