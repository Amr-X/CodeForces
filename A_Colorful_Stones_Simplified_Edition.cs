using System;

public class Program
{
    public static void Main(string[] args)
    {
        var stones = Console.ReadLine();
        var instructions = Console.ReadLine();

        int j = 0;
        for (int i = 0; i < instructions.Length; i++)
        {
            if (instructions[i] == stones[j])
            {
                j++;
            }
        }
        Console.WriteLine(j + 1);
    }
}
