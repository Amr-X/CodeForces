using System;
using System.Data.SqlTypes;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        var number = new StringBuilder(Console.ReadLine()); // "3434"

        for (int i = 0; i < number.Length; i++)
        {
            int d = number[i] - '0';
            if (d > 4)
            {
                if (i == 0 && d == 9)
                    continue;
                number[i] = (char)(9 - d + '0');
            }
        }
        Console.WriteLine(number.ToString());
    }
}
