namespace day3;

internal class Program
{
    private static void Main(string[] args)
    {
        var grid = File.ReadAllLines(args.FirstOrDefault() ?? "input.txt");
        var result = 0;

        for (int i = 0; i < grid.Length; i++)
        {
            for (int j = 0; j < grid[i].Length; j++)
            {
                if (grid[i][j] == '#')
                {
                    result += TryFindSquaresStartingAt(i, j, grid);
                }
            }
        }
        Console.WriteLine($"Squares found: {result}");
    }

    public static int TryFindSquaresStartingAt(int i, int j, string[] matrix)
    {
        // starting from a # find the next # on the same line
        // get the distance and check the other two corners if they exist
        // -> repeat til line is done
        // -> multiple square can start from same #

        int squaresFound = 0;

        var row = matrix[i];
        var currentSecondTree = j;
        var nextTree = row.IndexOf('#', currentSecondTree + 1);
        while (nextTree != -1)
        {
            currentSecondTree = nextTree;
            var diff = nextTree - j;

            if (i + diff < matrix.Length)
            {
                if (matrix[i + diff][j] == '#' && matrix[i + diff][j + diff] == '#')
                {
                    squaresFound++;
                }
            }
            nextTree = row.IndexOf('#', currentSecondTree + 1);
        }
        return squaresFound;
    }
}
