/*
 * r = 1
 * o = 2
 * y = 3
 * g = 4
 * b = 5
 * v = 6
 */
var input = File.ReadLines("input.txt").First();

// var test = "roygbv"; // should give 11
var ColorValues = new Dictionary<char, int>
{
    ['r'] = 0,
    ['o'] = 1,
    ['y'] = 2,
    ['g'] = 3,
    ['b'] = 4,
    ['v'] = 5,
};

static int Dist(int from, int to) => (to - from + 5) % 6 + 1;
static int CalculateDistance(string input)
{
    var key = "roygbv";
    var result = 0;
    var current = 0;
    foreach (var a in input)
    {
        var next = key.IndexOf(a);
        result += Dist(current, next);
        current = next;
    }

    return result;
}

Console.WriteLine(CalculateDistance(input));

// part two rearragne input to make the distance travelled longest
// sort the input string r -> v -> b -> g -> y -> o
var colorToVal = new Dictionary<char, int>
{
    ['r'] = 0,
    ['o'] = 5,
    ['y'] = 4,
    ['g'] = 3,
    ['b'] = 2,
    ['v'] = 1,
};

var sortedTest = new string([.. input.OrderBy(a => colorToVal[a])]);

Console.WriteLine(CalculateDistance(sortedTest));

// better solution for part 2
// find lowest existing val
// total = 6 * N - (sum of backward steps)

var key = "roygbv";
var backwardsSteps = input.Where(c => c != 'r').Select(c => key.IndexOf(c)).DefaultIfEmpty(6).Min();

var result = 6 * input.Length - (6 - backwardsSteps);
Console.WriteLine(result);
