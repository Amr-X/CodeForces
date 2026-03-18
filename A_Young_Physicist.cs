using System;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int sumX = 0;
        int sumY = 0;
        int sumZ = 0;

        while (t-- > 0)
        {
            int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
            sumX += arr[0];
            sumY += arr[1];
            sumZ += arr[2];
        }

        Console.WriteLine((sumX == 0 && sumY == 0 && sumZ == 0) ? "YES" : "NO");
    }
}
