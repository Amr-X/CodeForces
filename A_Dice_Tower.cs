using System;

public class Program
{
    private static List<int> GetSidesLeft(int left, int right)
    {
        bool[] set = new bool[6 + 1];
        set[left] = true;
        set[right] = true;
        set[7 - left] = true;
        set[7 - right] = true;
        var result = new List<int>(2);
        for (int i = 1; i < set.Length; i++)
        {
            if (!set[i])
                result.Add(i);
        }
        return result;
    }

    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        int fTop = int.Parse(Console.ReadLine());
        int fBottom = 7 - fTop;
        var set = new HashSet<int>();
        set.Add(fBottom);

        while (t-- > 0)
        {
            var sides = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int left = sides[0];
            int right = sides[1];
            var sidesLeft = GetSidesLeft(left, right);
            foreach (var side in sidesLeft)
            {
                if (!set.Add(side))
                {
                    Console.WriteLine("NO");
                    return;
                }
            }
        }
        Console.WriteLine("YES");
    }
}
