using System;
using System.Runtime.CompilerServices;

public class Program
{
    public static void Main(string[] args)
    {
        Console.ReadLine();

        string line = Console.ReadLine(); // "D" or "A"
        int count = 0;
        foreach (char ch in line)
        {
            if (ch == 'A')
                count++;
            else if (ch == 'D')
                count--;
        }
        Console.WriteLine(
            (count > 0) ? "Anton"
            : (count < 0) ? "Danik"
            : "Friendship"
        );
    }
}
