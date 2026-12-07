Console.WriteLine("Start");
var input = File.ReadAllLines("input.txt").First();
var len = input.Length;
Console.WriteLine($"Input Read: {input}");

List<Command> commands = [];

for (int i = 0; i < len; i++)
{
    if (input[i] == '[')
    {
        for (int j = i + 1; j < len; j++)
        {
            if (input[j] == ']')
            {
                var start = i + 1;
                var end = j;
                var raw_command = input[start..end];
                if (raw_command.Contains("->"))
                {
                    commands.Add(new Replace(raw_command));
                }
                else if (raw_command.Contains("oct"))
                {
                    commands.Add(new Octal(raw_command));
                }
                else if (raw_command.Contains('*'))
                {
                    commands.Add(new Multiply(raw_command));
                }
                else if (raw_command.Contains("bksp"))
                {
                    commands.Add(new Backspace(raw_command));
                }
                else if (raw_command.Contains('/'))
                {
                    commands.Add(new Divide(raw_command));
                }
                else
                {
                    commands.Add(new Append(raw_command));
                }
                Console.WriteLine($"Start {start} - End {end} - {commands.Last().Value}");
                break;
            }
        }
    }
}

// run through all commands once
var test = "0";
foreach (var command in commands)
{
    Console.WriteLine($"Current number: {test}");
    test = command.Apply(test);
}
Console.WriteLine(test);

// every number that they can reach with at most three button presses (starting from the screen displaying 0).
// bfs approach
var seen = new HashSet<string> { "0" };
var frontier = new List<string> { "0" };

for (int depth = 0; depth < 3 && frontier.Count > 0; depth++)
{
    var next = new List<string>();
    foreach (var v in frontier)
    {
        foreach (var command in commands)
        {
            string r = command.Apply(v);
            if (seen.Add(r))
            {
                next.Add(r);
            }
        }
    }
    frontier = next;
}

var total = seen.Sum(int.Parse);
Console.WriteLine(total);

// Part 2: Any number of button presses
// But max is 4 digits
// If a button would cause digit to go above 4 digits it does nothing!
seen = new HashSet<string> { "0" };
frontier = new List<string> { "0" };

for (int depth = 0; frontier.Count > 0; depth++)
{
    var next = new List<string>();
    foreach (var v in frontier)
    {
        foreach (var command in commands)
        {
            string r = command.Apply(v);
            if (seen.Add(r))
            {
                next.Add(r);
            }
        }
    }
    frontier = next;
}

total = seen.Sum(int.Parse);
Console.WriteLine(total);

class Backspace(string value) : Command(value)
{
    public override string Apply(string input)
    {
        if (input.Length < 2)
        {
            return "0";
        }
        var end = input.Length - 1;
        return input[0..end];
    }
}

class Divide(string value) : Command(value)
{
    public override string Apply(string input)
    {
        var diff_val = int.Parse(Value[1..]);
        var input_num = int.Parse(input);
        var result = input_num / diff_val;

        return result.ToString();
    }
}

class Multiply(string value) : Command(value)
{
    public override string Apply(string input)
    {
        var mul_val = int.Parse(Value[1..]);
        var input_num = int.Parse(input);
        var result = input_num * mul_val;
        // part 2 guard:
        if (result > 9999)
        {
            return input;
        }

        return result.ToString();
    }
}

class Append(string value) : Command(value)
{
    public override string Apply(string input)
    {
        if (input == "0")
        {
            return Value;
        }

        // part 2 guard
        if (input.Length == 4)
        {
            return input;
        }
        return input + Value;
    }
}

class Octal(string value) : Command(value)
{
    public override string Apply(string input)
    {
        var result = Convert.ToString(int.Parse(input), 8);
        if (result.Length > 4)
        {
            return input;
        }
        return result;
    }
}

class Replace(string value) : Command(value)
{
    public override string Apply(string input)
    {
        var old_char = Value[0];
        var new_char = Value[3];
        return input.Replace(old_char, new_char);
    }
}

abstract class Command(string value)
{
    public string Value { get; init; } = value;

    public abstract string Apply(string input);
}
