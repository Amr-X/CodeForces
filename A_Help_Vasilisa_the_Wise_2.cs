using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        var input = Console.ReadLine().Split();
        int r1 = int.Parse(input[0]);
        int r2 = int.Parse(input[1]);

        input = Console.ReadLine().Split();
        int c1 = int.Parse(input[0]);
        int c2 = int.Parse(input[1]);

        input = Console.ReadLine().Split();
        int d1 = int.Parse(input[0]);
        int d2 = int.Parse(input[1]);

        // All Possible Matrices
        for (int a = 1; a <= 9; a++)
        {
            for (int b = 1; b <= 9; b++)
            {
                for (int c = 1; c <= 9; c++)
                {
                    for (int d = 1; d <= 9; d++)
                    {
                        var set = new HashSet<int> { a, b, c, d };
                        if (set.Count < 4)
                            continue;

                        if (IsMatrixValid())
                        {
                            Console.WriteLine(a + " " + b);
                            Console.WriteLine(c + " " + d);
                            return;
                        }
                        bool IsMatrixValid()
                        {
                            return a + b == r1
                                && c + d == r2
                                && a + c == c1
                                && b + d == c2
                                && a + d == d1
                                && b + c == d2;
                        }
                    }
                }
            }
        }

        Console.WriteLine("-1");
    }
}
