using System;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        Console.ReadLine();
        var word = Console.ReadLine().DistinctBy(c => char.ToLower(c)).ToArray();
        Console.WriteLine(word.Length == 26 ? "YES" : "NO");
    }
}
