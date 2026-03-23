using System;
using System.Runtime.InteropServices.Marshalling;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int countOfNumbers = 0;
        while (t-- > 0)
        {
            var partiViews = Console.ReadLine().Split().Select(int.Parse).ToArray();
            countOfNumbers += (partiViews[0] + partiViews[1] + partiViews[2] >= 2) ? 1 : 0;
        }
        Console.WriteLine(countOfNumbers);
    }
}
