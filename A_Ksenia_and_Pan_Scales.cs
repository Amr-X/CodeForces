using System;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        var scales = Console.ReadLine().Split('|');
        var weights = Console.ReadLine();
        var first = new StringBuilder(scales[0]);
        var second = new StringBuilder(scales[1]);

        // Quick check here
        // if(weights.Length < )

        foreach (var weight in weights)
        {
            StringBuilder min = (first.Length < second.Length) ? first : second;
            min.Append(weight);
        }
        if (first.Length != second.Length)
        {
            Console.WriteLine("Impossible");
            return;
        }
        Console.WriteLine($"{first}|{second}");
    }
}
