// Somehow I should'v seen the pattern
// I took hint for this one

// Here it is
// 1,2,3,4,5,...,10,11,...
// 11,22,33,44,55,...,1001,1111,...

using System;

var number = Console.ReadLine()!;
Console.WriteLine($"{number}{new string([.. number.Reverse()])}");

// Shit problem tbh
