using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int t = input[0];
        int k = input[1];
        int count = 0;
        while (t-- > 0)
        {
            int num = int.Parse(Console.ReadLine());
            var set = new HashSet<int>();
            while (num > 0)
            {
                int d = num % 10;
                num /= 10;
                if (d > k)
                    continue;
                set.Add(d);
            }
            if (set.Count == k + 1)
                count++;
        }
        Console.WriteLine(count);
    }
}
