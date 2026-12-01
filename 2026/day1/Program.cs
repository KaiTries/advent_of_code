var top3 = File.ReadLines("input.txt")
    .Select(int.Parse)
    .GroupBy(n => n)
    .OrderByDescending(n => n.Count())
    .Take(3);

var result = 1;
foreach (var g in top3)
{
    Console.WriteLine($"{g.Key}: {g.Count()}");
    result *= g.Key;
}

// PART ONE SOLUTION
Console.WriteLine(result);

var bottom3 = File.ReadLines("input.txt")
    .Select(int.Parse)
    .GroupBy(n => n)
    .OrderBy(n => n.Count())
    .Take(3);

var result2 = 1;
foreach (var g in bottom3)
{
    Console.WriteLine($"{g.Key}: {g.Count()}");
    result2 *= g.Key;
}

// PART ONE SOLUTION
Console.WriteLine(result2);
