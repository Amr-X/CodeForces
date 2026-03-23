// Let's think
// We have an increasing array that has some segment that is decreasing.

// Ex. [1, 2, 4, 5 ,(9,7,6) ,10, 11 ]
// We can find this segment by using two pointers, one from left and one from right
// Once we do that, we just sort the segment and check if whole array is sorted

using static System.Console;

static bool IsSorted(int[] arr)
{
    for (int i = 0; i < arr.Length - 1; i++)
    {
        if ((arr[i] > arr[i + 1]))
            return false;
    }
    return true;
}

var n = int.Parse(ReadLine()!);
var nums = ReadLine()!.Split().Select(int.Parse).ToArray();

int left = 0,
    right = nums.Length - 1;

// From left
while (left + 1 < nums.Length && nums[left] <= nums[left + 1])
    left++;

// Sorted already?
if (left >= nums.Length - 1)
{
    WriteLine("yes");
    WriteLine("1 1"); // First element - Anything is fine
    return;
}

// From right
while (right - 1 >= 0 && nums[right] >= nums[right - 1])
    right--;

// Reverse that segment
Array.Reverse(nums, left, right - left + 1);

// Is Sorted
if (IsSorted(nums))
{
    WriteLine("yes");
    WriteLine($"{left + 1} {right + 1}");
}
else
{
    WriteLine("no");
}
