var input = File.ReadAllLines("input.txt");
var NumsAndNeighbours = new Dictionary<int, HashSet<int>>();

foreach (var line in input)
{
    var split = line.Split('-');
    var firstNum = int.Parse(split.First());
    if (!NumsAndNeighbours.TryGetValue(firstNum, out HashSet<int>? value))
    {
        value = [];
        NumsAndNeighbours[firstNum] = value;
    }
    var otherNums = split[1].Split(',');
    foreach (var num in otherNums)
    {
        value.Add(int.Parse(num));
    }
}

var currCount = 4;
while (NumsAndNeighbours.Keys.Count > 1)
{
    if (!NumsAndNeighbours.Any(x => x.Value.Count == currCount))
    {
        currCount--;
        continue;
    }
    var nodeWithMostNeighboursKey = NumsAndNeighbours.First(x => x.Value.Count == currCount).Key;
    NumsAndNeighbours.Remove(nodeWithMostNeighboursKey);
    var emptyNodes = new List<int>();
    foreach (var e in NumsAndNeighbours)
    {
        e.Value.Remove(nodeWithMostNeighboursKey);
        if (e.Value.Count == 0)
        {
            emptyNodes.Add(e.Key);
        }
    }
    foreach (var d in emptyNodes)
    {
        NumsAndNeighbours.Remove(d);
    }
}

foreach (var e in NumsAndNeighbours)
{
    Console.WriteLine($"{e.Key}");
}
