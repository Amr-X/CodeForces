using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int k = input[0];
        int r = input[1];
        int count = 1;

        while (true)
        {
            int rest = (k * count) % 10;
            if (rest == r || rest == 0)
            {
                Console.WriteLine(count);
                break;
            }
            count++;
        }
    }
}
