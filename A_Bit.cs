using System;

public class Program
{
    public static void Main(string[] args)
    {
        int x = 0;
        int t = int.Parse(Console.ReadLine());
        while (t-- > 0)
        {
            string line = Console.ReadLine();
            if (line.Contains("+"))
                x++;
            else
                x--;
        }
        Console.WriteLine(x);
    }
}
