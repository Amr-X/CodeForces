using System;

public class Program
{
    public static void Main(string[] args)
    {
        var stripsCalories = Console.ReadLine().Split().Select(int.Parse).ToArray();
        var input = Console.ReadLine();

        int total = 0;
        foreach (char ch in input)
        {
            total += stripsCalories[int.Parse(ch.ToString()) - 1];
        }
        Console.WriteLine(total);
    }
}
