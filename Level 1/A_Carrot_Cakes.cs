using System;

public class Program
{
    public static void Main(string[] args)
    {
        var input = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int cakesNeeded = input[0];
        int speed = input[1];
        int cakes = input[2];
        int ovenTime = input[3];

        // Without oven
        decimal timeNoOven = Math.Ceiling(cakesNeeded / (decimal)cakes) * speed;
        // With Oven
        decimal newCakesNeeded = cakesNeeded - (cakes * Math.Floor(ovenTime / (decimal)cakes));
        decimal timeOven = ovenTime + Math.Ceiling(newCakesNeeded / (decimal)cakes / 2) * speed;

        if (timeNoOven <= timeOven)
        {
            Console.WriteLine("NO");
        }
        else
        {
            Console.WriteLine("YES");
        }
    }
}
