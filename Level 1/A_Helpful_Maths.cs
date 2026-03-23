using System;

public class Program
{
    public static void Main(string[] args)
    {
        var s = Console
            .ReadLine()
            .Where(char.IsNumber)
            .Select(c => int.Parse(c.ToString()))
            .ToArray();
        Array.Sort(s);
        Console.WriteLine(string.Join("+", s));
    }
}
