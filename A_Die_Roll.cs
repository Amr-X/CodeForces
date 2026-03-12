using System.Data;
using System.Numerics;

public class Program
{
    public static void Main(string[] args)
    {
        var inputs = Console.ReadLine().Split().Select(int.Parse).ToArray();
        int y = inputs[0];
        int w = inputs[1];
        int numerator = (6 - int.Max(y, w)) + 1; // Possibilities
        int denominator = 6; // Out of 6
        int gcd = (int)BigInteger.GreatestCommonDivisor((int)numerator, (int)denominator);
        Console.WriteLine($"{numerator / gcd}/{denominator / gcd}");

        // We need irreducible
        // 2/6 -> 1/3 - 1/6 -> 1/6 - 4/6 -> 2/3
        // We need to device by the GCD
        // 2/6 -> GCD = 2 , 1/6 -> GCD = 6, 4/6 -> GCD = 2
    }
}
