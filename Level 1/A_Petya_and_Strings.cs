using System;
using System.Runtime.InteropServices;

public class Program
{
    public static void Main(string[] args)
    {
        string string1 = Console.ReadLine().ToLower();
        string string2 = Console.ReadLine().ToLower();
        int result = string1.CompareTo(string2);
        Console.WriteLine(result);
    }
}
