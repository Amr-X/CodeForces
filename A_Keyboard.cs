using System;
using System.Globalization;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        // The better idea is to use Dict<char,prevchar>
        // But since all rows of keyboard is just 10
        // I can use that to get the prev - Storing them in array or string

        char? dir = Console.ReadLine()?[0];
        string message = Console.ReadLine();
        string keyboard = "qwertyuiopasdfghjkl;zxcvbnm,./";
        var result = new StringBuilder(message.Length);
        int step = dir == 'R' ? -1 : 1;

        for (int i = 0; i < message.Length; i++)
        {
            int idx = keyboard.IndexOf(message[i]);
            result.Append(keyboard[idx + step]);
        }
        Console.WriteLine(result);
    }
}
