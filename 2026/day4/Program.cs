var input = File.ReadAllLines("input.txt");

// tests
(string Line, int Expected)[] examples =
[
    ("rgbrgbrgbr", 3),
    ("?rv", 2),
    ("o??v???y", 5),
    ("??bg?v??", 4),
    ("??b?????", 1),
    ("???", 1),
];
foreach (var (line, expected) in examples)
{
    var actual = InstructionsForLine(line);
    if (actual != expected)
        throw new Exception($"{line}: expected {expected}, got {actual}");
}

var totalInstructinsNeeded = 0;
foreach (var line in input)
{
    // code
    totalInstructinsNeeded += InstructionsForLine(line);
}

Console.WriteLine(totalInstructinsNeeded);

// find shortest sequence that can be used to print the line
// ? can be any char
// chain sequence once it gets too long it will just be cut off
static int InstructionsForLine(string line)
{
    for (int i = 1; i < line.Length; i++)
    {
        if (ApplyKey(i, line))
        {
            return i;
        }
    }
    return line.Length;
}

static bool ApplyKey(int keyLength, string line)
{
    char[] key = new char[keyLength];
    Array.Fill(key, '?');

    for (int i = 0; i < line.Length; i++)
    {
        ref var slot = ref key[i % keyLength];
        if (line[i] == '?' || slot == line[i])
        {
            continue;
        }
        if (slot == '?')
        {
            slot = line[i];
            continue;
        }
        return false;
    }
    return true;
}

// part 2 -> its actually just one barcode
// make it a single line and try again

var oneBigBarcode = input.Aggregate("", (a, c) => a + c);
Console.WriteLine(InstructionsForLine(oneBigBarcode));
