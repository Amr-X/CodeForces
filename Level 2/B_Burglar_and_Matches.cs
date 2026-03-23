using System;
using System.Numerics;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int t = input[1];
        var containerData = new List<(int matchNum, int matchboxNum)>();
        while (t-- > 0)
        {
            var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
            // arr[0] -> Matchboxes in container
            // arr[1] -> Matches number in each Matchbox
            containerData.Add((arr[1], arr[0])); // Flipped
        }
        containerData.Sort();

        int total = 0;
        for (int i = containerData.Count - 1; i >= 0; i--)
        {
            // Renaming
            (int matchNum, int matchboxNum) = (
                containerData[i].matchNum,
                containerData[i].matchboxNum
            );
            if (matchboxNum <= n)
            {
                total += matchboxNum * matchNum;
                n -= matchboxNum;
            }
            else
            {
                total += n * matchNum;
                n = 0;
                break;
            }
        }
        Console.WriteLine(total);
    }
}
