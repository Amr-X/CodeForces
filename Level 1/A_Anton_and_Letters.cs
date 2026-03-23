using System;

public class Program
{
    public static void Main(string[] args)
    {
        char[] set = Console.ReadLine().Where(char.IsLetter).ToArray();
        var hashSet = new HashSet<char>();
        foreach (char ch in set)
        {
            if (!hashSet.Contains(ch))
                hashSet.Add(ch);
        }
        Console.WriteLine(hashSet.Count);
    }
}
