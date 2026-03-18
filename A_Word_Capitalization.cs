using System;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        string word = Console.ReadLine();
        Console.WriteLine(char.ToUpper(word[0]) + word.Substring(1));
    }
}
