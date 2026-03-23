using System;
using System.Drawing;
using System.Text;

public class Program
{
    public static void Main(string[] args)
    {
        string colors = "ROYGBIV";
        StringBuilder s = new StringBuilder();

        int n = int.Parse(Console.ReadLine());
        int t = n / 7;
        while (t-- > 0)
            s.Append(colors);

        // for the rest
        int remain = n % 7;
        string suffix = remain switch
        {
            1 => "G",
            2 => "GB",
            3 => "YGB",
            4 => "YGBI",
            5 => "OYGBI",
            6 => "ROYGBI",
            _ => "",
        };
        s.Append(suffix);
        Console.WriteLine(s.ToString());
    }
}
