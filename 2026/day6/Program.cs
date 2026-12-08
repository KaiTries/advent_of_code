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
        var parsedNum = int.Parse(num);
        value.Add(parsedNum);
        if (!NumsAndNeighbours.TryGetValue(parsedNum, out HashSet<int>? innerValue))
        {
            innerValue = [];
            NumsAndNeighbours[parsedNum] = innerValue;
        }
        innerValue.Add(firstNum);
    }
}

var outerLayer = NumsAndNeighbours
    .Where(static x => x.Value.Count < 4)
    .Select(static x => x.Key)
    .ToHashSet();
while (NumsAndNeighbours.Keys.Count > 1)
{
    var tempSet = new HashSet<int>();
    foreach (var key in outerLayer)
    {
        foreach (var n in NumsAndNeighbours[key])
        {
            NumsAndNeighbours[n].Remove(key);
            if (!outerLayer.Contains(n))
            {
                tempSet.Add(n);
            }
        }
        ;
        NumsAndNeighbours.Remove(key);
    }
    outerLayer = tempSet;
}

foreach (var e in NumsAndNeighbours)
{
    Console.WriteLine($"{e.Key}");
}
