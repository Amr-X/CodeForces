using System;
using System.IO.Pipelines;

public class Program
{
    public static void Main(string[] args)
    {
        var word = Console.ReadLine();
        char currentChar = 'a';
        int result = 0;
        foreach (char ch in word)
        {
            int x = int.Abs(ch - currentChar);
            result += (x >= 26 / 2) ? 26 - x : x;
            currentChar = ch;
        }
        Console.WriteLine(result);
    }
}
