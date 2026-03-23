using static System.Console;

var (n, x) = ReadTwoInts();
var subjects = ReadInts();

Array.Sort(subjects); // Make him study the few content subjects first;

long totalTime = 0;
foreach (var chapters in subjects)
{
    totalTime += (long)chapters * x;
    if (x == 1)
        continue;
    x--;
}
WriteLine(totalTime);

static (int, int) ReadTwoInts()
{
    int[] line = [.. Console.ReadLine().Split().Select(int.Parse)];
    return (line[0], line[1]);
}
static int[] ReadInts() => [.. Console.ReadLine().Split().Select(int.Parse).ToArray()];
