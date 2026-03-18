using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int people = input[0];
        int packs = input[1];
        int distress = 0;

        while (people-- > 0)
        {
            var line = Console.ReadLine().Split().ToArray();
            string op = line[0];
            int pack = int.Parse(line[1]);
            if (op == "+")
            {
                packs += pack;
            }
            else if (op == "-")
            {
                if (packs >= pack)
                {
                    packs -= pack;
                }
                else
                {
                    distress++;
                }
            }
        }
        Console.WriteLine(packs + " " + distress);
    }
}
