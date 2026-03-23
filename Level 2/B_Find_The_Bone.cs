using System.ComponentModel;
using static System.Console;

var (n, m, k) = Read3Ints();
var holes = new HashSet<int>(Read0BasedInts());
int bone = GetBone(holes, k);
WriteLine(bone + 1);

static int GetBone(HashSet<int> holes, int k)
{
    int bone = 0;
    if (holes.Contains(bone))
        return bone;
    while (k-- > 0)
    {
        (int i, int j) = ReadSwap();
        if (i == bone)
            bone = j;
        else if (j == bone)
            bone = i;
        if (holes.Contains(bone))
            break;
    }
    return bone;
}
static int[] ReadInts() => [.. ReadLine()!.Split().Select(int.Parse)];
static int[] Read0BasedInts() => [.. ReadLine()!.Split().Select(x => int.Parse(x) - 1)];
static (int, int, int) Read3Ints()
{
    int[] input = ReadInts();
    return (input[0], input[1], input[2]);
}
static (int, int) ReadSwap()
{
    int[] input = ReadInts();
    return (input[0] - 1, input[1] - 1);
}
