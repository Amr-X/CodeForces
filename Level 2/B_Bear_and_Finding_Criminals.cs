using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = input[0];
        int a = input[1] - 1;

        var cites = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int count = cites[a]; // Edge case for where he is

        int i = a + 1; //++
        int j = a - 1; //--

        while (i < cites.Length && j >= 0)
        {
            int total = cites[j--] + cites[i++];
            if (total >= 2)
                count += total;
        }
        while (i < cites.Length)
            count += cites[i++];
        while (j >= 0)
            count += cites[j--];
        Console.WriteLine(count);
    }
}
