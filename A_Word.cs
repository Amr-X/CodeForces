using System;

public class Program
{
    public static void Main(string[] args)
    {
        string word = Console.ReadLine();
        int count = -1;
        foreach (char ch in word)
        {
            if (char.IsUpper(ch))
                count++;
            else
                count--;
        }
        string resultWord = int.IsPositive(count) ? word.ToUpper() : word.ToLower();
        Console.WriteLine(resultWord);
    }
}
