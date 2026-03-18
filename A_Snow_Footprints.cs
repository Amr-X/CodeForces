using System;
using System.Reflection.Metadata;

public class Program
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        string street = Console.ReadLine();

        int i = 0;
        while (i < street.Length && street[i] == '.')
            i++;
        int f = i;
        while (i < street.Length && street[i] != '.')
            i++;
        int l = i - 1;

        int s = 0;
        int t = 0;

        if (street[f] == 'R' && street[l] == 'R')
        {
            s = f;
            t = l + 1;
        }
        else if (street[f] == 'L' && street[l] == 'L')
        {
            s = l;
            t = f - 1;
        }
        else
        {
            // You can't have LLLLRRR
            int k = f;
            while (k < street.Length && street[k] == 'R')
                k++;

            s = f;
            t = k - 1;
        }

        Console.WriteLine(s + 1 + " " + (t + 1));
    }
}
