using System;

public class Program
{
    public static void Main(string[] args)
    {
        var inputs = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int a = inputs[0];
        int b = inputs[1];
        int years = 0;
        while (a <= b)
        {
            a *= 3;
            b *= 2;
            years++;
        }
        Console.WriteLine(years);
    }
}
