using System.Drawing;

var nums = System.IO.File.ReadAllLines(args[0])
    .Select(int.Parse)
    .GroupBy(o => o)
    .Select(g => (Value: g.Key, Count: g.Count()))
    .OrderByDescending(o => o.Count)
    .Select(o => o.Value)
    .ToArray();

Console.WriteLine(nums.Take(3).Aggregate((a, b) => a * b));
Console.WriteLine(nums.Reverse().Take(3).Aggregate((a, b) => a * b));
