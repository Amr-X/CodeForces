using System;
using System.Security.AccessControl;

public class Program
{
    public static void Main(string[] args)
    {
        Console.ReadLine();

        var input = Console.ReadLine().Split().Select(int.Parse);
        var coins = from coin in input orderby coin descending select coin;
        int rest = coins.Sum();
        int grabbed = 0;
        var currentCoin = coins.GetEnumerator();
        int i = 0;
        while (grabbed <= rest && currentCoin.MoveNext())
        {
            grabbed += currentCoin.Current;
            rest -= currentCoin.Current;
            i++;
        }
        Console.WriteLine(i);
    }
}
