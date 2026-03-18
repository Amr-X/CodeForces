using System;

public class Program
{
    private static string abbrev(string word)
    {
        return word[0].ToString() + (word.Length - 2) + word[word.Length - 1].ToString();
    }

    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            var word = Console.ReadLine();
            if (word.Length > 10)
            {
                word = abbrev(word);
            }
            Console.WriteLine(word);
        }
    }
}
