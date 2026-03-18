using System;

public class Program
{
    public static void Main(string[] args)
    {
        string line = Console.ReadLine();
        var set = new HashSet<char>();

        foreach (char ch in line)
        {
            if (!set.Contains(ch))
                set.Add(ch);
        }
        bool isGirl = set.Count % 2 == 0;
        Console.WriteLine(isGirl ? "CHAT WITH HER!" : "IGNORE HIM!");
    }
}
