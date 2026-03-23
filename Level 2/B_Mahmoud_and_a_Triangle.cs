using static System.Console;

int n = int.Parse(ReadLine()!);
int[] arr = [.. ReadLine()!.Split().Select(int.Parse)];
Array.Sort(arr);
for (int i = 0; i < n - 2; i++)
{
    if (arr[i] + arr[i + 1] > arr[i + 2])
    {
        WriteLine("YES");
        return;
    }
}
WriteLine("NO");
