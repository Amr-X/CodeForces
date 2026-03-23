using System;
using System.Linq;

public class Program
{
    public static void Main(string[] args)
    {
        int[] data = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = data[0];
        int k = data[1];

        int[] heights = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int sum = 0;
        for (int i = 0; i < k; i++)
            sum += heights[i];

        int minSum = sum;
        int j = 0; // 0-based

        for (int i = k; i < n; i++)
        {
            sum += heights[i] - heights[i - k];

            int start = i - k + 1;
            if (sum < minSum)
            {
                minSum = sum;
                j = start;
            }
        }

        Console.WriteLine(j + 1);
    }
}
