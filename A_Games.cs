using System;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        var teams = new (int primary, int secondary)[t];
        for (int i = 0; i < t; i++)
        {
            var inputArr = Console.ReadLine().Split().Select(int.Parse).ToArray();
            teams[i].primary = inputArr[0];
            teams[i].secondary = inputArr[1];
        }
        int count = 0;
        for (int i = 0; i < teams.Length; i++)
        {
            // Current Team - Their playground
            var currentTeam = teams[i];
            for (int j = 0; j < teams.Length; j++)
            {
                if (i == j)
                    continue;
                if (currentTeam.primary == teams[j].secondary)
                    count++;
            }
        }
        Console.WriteLine(count);
    }
}
