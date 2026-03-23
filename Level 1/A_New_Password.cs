using System;
using System.Text;

public class Program
{
    private static char GetRandomChar()
    {
        Random r = new Random();
        return (char)r.Next('a', 'z' + 1); // Exclusive
    }

    public static void Main(string[] args)
    {
        int[] arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int n = arr[0];
        int k = arr[1];
        var charSet = new HashSet<char>(k);
        StringBuilder s = new StringBuilder(n);
        while (s.Length < n)
        {
            char c = GetRandomChar();
            if (s.Length == 0 || c != s[s.Length - 1]) // Can't be adjacent
            {
                if (charSet.Count < k) // Still new chars?
                {
                    if (charSet.Add(c))
                    { // Unique new Char?
                        s.Append(c); // Okay
                    }
                    else
                    {
                        continue; // We need first k to be unique, Again
                    }
                }
                else // Exceeded k unique chars?
                {
                    if (charSet.Contains(c)) // Only char that already exist
                    {
                        s.Append(c);
                    }
                }
            }
        }
        Console.WriteLine(s.ToString());

        // Or this, Lol, Some abcd string and repeat
        // for (int i = 0; i < n; i++)
        // Console.Write((char)('a' + (i % k)));
    }
}
