using System.Drawing;

var nums = System.IO.File.ReadAllLines(args[0])
    .Select(int.Parse)
    .GroupBy(o => o)
    .Select(g => (Value: g.Key, Count: g.Count()))
    .ToArray();

var result = nums
    .OrderByDescending(o => o.Count)
    .Take(3)
    .Select(o => o.Value)
    .Aggregate((a, b) => a * b);

Console.WriteLine(result);
