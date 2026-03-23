using System;

public class Program
{
    public static void Main(string[] args)
    {
        int wiresNumber = int.Parse(Console.ReadLine());
        int[] wires = Console.ReadLine().Split().Select(int.Parse).ToArray();

        int shotsNumber = int.Parse(Console.ReadLine());
        while (shotsNumber-- > 0)
        {
            var arr = Console.ReadLine().Split().Select(int.Parse).ToArray();
            int wire = arr[0];
            int i = wire - 1;
            int bird = arr[1];

            int r = wires[i] - bird;
            int l = bird - 1;

            wires[i]--;

            wires[i] -= l;
            if (i > 0)
                wires[i - 1] += l;

            wires[i] -= r;
            if (i < wires.Length - 1)
                wires[i + 1] += r;
        }
        Array.ForEach(wires, i => Console.WriteLine(i));
    }
}
