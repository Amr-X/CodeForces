using static System.Console;

var (n, m, x) = Read3Ints();
var (charactersPositions, shiftKeys) = ReadKeyboard(n, m);

int t = ReadInt();
string text = ReadLine()!;

int count = OutOfReachCount(charactersPositions, shiftKeys, text, x);
WriteLine(count);

///////////////////////////////////////////////////////////////////////////////////////////////////////////

static int[] ReadInts() => [.. ReadLine()!.Split().Select(int.Parse)];
static int ReadInt() => int.Parse(ReadLine()!);
static (int, int, int) Read3Ints()
{
    var input = ReadInts();
    return (input[0], input[1], input[2]);
}
static int OutOfReachCount(
    Dictionary<char, List<(int i, int j)>> charactersPositions,
    List<(int i, int j)> shiftKeys,
    string text,
    double x
)
{
    var reachableWithShift = new HashSet<char>();
    if (shiftKeys.Count > 0)
    {
        foreach (var (ch, positions) in charactersPositions)
        {
            bool canDo = false;
            foreach (var pos in positions)
            {
                foreach (var shiftKey in shiftKeys)
                {
                    if (Euclidean(shiftKey, pos) <= x)
                    {
                        canDo = true;
                        break;
                    }
                }
                if (canDo)
                    break;
            }

            if (canDo)
                reachableWithShift.Add(ch);
        }
    }

    int count = 0;
    foreach (char ch in text)
    {
        char lowerCh = char.ToLower(ch);
        bool exist = charactersPositions.TryGetValue(lowerCh, out var positions); // Exist in keyboard?
        if (!exist)
            return -1; // No
        if (char.IsUpper(ch)) // Capital and exist in keyboard
        {
            if (shiftKeys.Count <= 0)
                return -1; // Don't have shift key?

            if (!reachableWithShift.Contains(lowerCh)) // Little Vasya have to use his other hand unfortunately
                count++;
        }
    }
    return count;

    static double Euclidean((double x1, double y1) X, (double x2, double y2) Y) =>
        Math.Sqrt(Math.Pow(X.x1 - Y.x2, 2) + Math.Pow(X.y1 - Y.y2, 2));
}

static (Dictionary<char, List<(int i, int j)>>, List<(int i, int j)>) ReadKeyboard(int n, int m)
{
    var charactersPositions = new Dictionary<char, List<(int i, int j)>>();
    var shiftKeys = new List<(int i, int j)>();

    for (int i = 0; i < n; i++)
    {
        string row = ReadLine()!;
        for (int j = 0; j < m; j++)
        {
            char ch = row[j];
            if (ch == 'S')
                shiftKeys.Add((i, j));
            else
            {
                if (!charactersPositions.TryGetValue(ch, out var positions))
                    charactersPositions.Add(ch, [(i, j)]); // Collection Initializer
                else
                    positions.Add((i, j));
            }
        }
    }
    return (charactersPositions, shiftKeys);
}
