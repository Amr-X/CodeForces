using System;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        int t = int.Parse(Console.ReadLine());
        string word = Console.ReadLine();
        var s = new StringBuilder(new string('\0', word.Length));
        int i = 0;
        int j = word.Length - 1;
        int k = j;
        while (k >= 0 && i <= j)
        {
            s[j--] = word[k--];
            if (k < 0)
                break;
            s[i++] = word[k--];
        }
        Console.WriteLine(s);
    }
}
