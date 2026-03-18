using System;
using System.Dynamic;
using System.Runtime.CompilerServices;

public class Program
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
        bool[] set = new bool[n + 1]; // Ignore 0
        Array.Fill(set, false);

        foreach (int number in arr)
        {
            // Is it what we need?
            if (number == n)
            {
                Console.Write(number + " ");
                n--;
                // Search for next in set - Did we see it?
                while (set[n])
                {
                    Console.Write(n + " ");
                    n--;
                }
                Console.WriteLine();
            }
            else
            {
                // Store in set
                Console.WriteLine();
                set[number] = true;
            }
        }
    }
}
