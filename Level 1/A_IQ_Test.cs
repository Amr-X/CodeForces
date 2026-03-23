using System;

public class Program
{
    public static void Main(string[] args)
    {
        int[] iDir = new int[] { 0, 1, 0, 1 };
        int[] jDir = new int[] { 0, 0, 1, 1 };
        var square = new char[4][];
        for (int i = 0; i < 4; i++)
            square[i] = Console.ReadLine().ToArray();

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                int white = 0;
                int black = 0;
                for (int k = 0; k < 4; k++)
                    _ = square[i + iDir[k]][j + jDir[k]] == '#' ? black++ : white++;
                if (black > 2 || white > 2)
                {
                    Console.WriteLine("YES");
                    return;
                }
            }
        }
        Console.WriteLine("NO");
    }
}
