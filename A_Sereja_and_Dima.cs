using System;

public class Program
{
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        var cardNumber = Console.ReadLine().Split().Select(int.Parse).ToList();

        int SScore = 0;
        int DScore = 0;
        int r = cardNumber.Count - 1;
        int l = 0;
        while (l <= r)
        {
            if (cardNumber[l] > cardNumber[r])
            {
                SScore += cardNumber[l];
                l++;
            }
            else
            {
                SScore += cardNumber[r];
                r--;
            }
            if (l > r)
                break;
            if (cardNumber[l] > cardNumber[r])
            {
                DScore += cardNumber[l];
                l++;
            }
            else
            {
                DScore += cardNumber[r];
                r--;
            }
            // Instead of this
            // Pick Max Card - Figure out who's score to add to
        }
        Console.WriteLine($"{SScore} {DScore}");
    }
}
