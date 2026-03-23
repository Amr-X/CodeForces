using System;
using System.Globalization;

public class Program
{
    public static void Main(string[] args)
    {
        string s = Console.ReadLine();
        if (s.Length == 1)
        {
            Console.WriteLine(0);
            return;
        }

        int count = 1; // first transformation: original number -> sum of its digits
        int sum = 0;

        foreach (char c in s)
            sum += c - '0';

        while (sum > 9)
        {
            int next = 0;
            while (sum > 0)
            {
                next += sum % 10;
                sum /= 10;
            }
            sum = next;
            count++;
        }

        Console.WriteLine(count);
    }
}
