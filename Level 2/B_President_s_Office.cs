using System;

public class Program
{
    public static void Main(string[] args)
    {
        string[] line = Console.ReadLine().Split();
        var matrixData = line.Take(2).Select(s => int.Parse(s)).ToArray();

        int n = matrixData[0];
        int m = matrixData[1];
        char mainColor = line[2].First();

        var matrix = new char[n][];
        for (var i = 0; i < matrix.Length; i++)
            matrix[i] = [.. Console.ReadLine()];

        var mainDesks = new List<(int i, int j)>();
        int[] i_dir = [-1, 0, 1, 0];
        int[] j_dir = [0, 1, 0, -1];
        var set = new HashSet<char>() { mainColor };
        for (int i = 0; i < matrix.Length; i++)
        {
            for (int j = 0; j < matrix[i].Length; j++)
            {
                if (matrix[i][j] == mainColor)
                {
                    for (int k = 0; k < i_dir.Length; k++)
                    {
                        int ni = i + i_dir[k];
                        int nj = j + j_dir[k];
                        if (ni >= 0 && ni < matrix.Length && nj >= 0 && nj < matrix[i].Length)
                        {
                            char neighborColor = matrix[ni][nj];
                            if (neighborColor != '.')
                                set.Add(neighborColor);
                        }
                    }
                }
            }
        }

        Console.WriteLine(set.Count - 1);
    }
}
