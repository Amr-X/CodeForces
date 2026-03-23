using System;
using System.Security.Principal;

public class Program
{
    private static (int i, int j) GetPos()
    {
        for (int i = 0; i < 5; i++)
        {
            var inputArray = Console.ReadLine().Split().Select(int.Parse).ToArray();
            for (int j = 0; j < 5; j++)
            {
                if (inputArray[j] == 1)
                    return (i, j);
            }
        }
        return (-1, -1);
    }

    public static void Main(string[] args)
    {
        (int i, int j) = GetPos();
        int ans = Math.Abs(i - 2) + Math.Abs(j - 2);
        Console.WriteLine(ans);
    }
}
