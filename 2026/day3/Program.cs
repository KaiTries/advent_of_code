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
                    result += TryFindRotatedSquaresStartingAt(i, j, grid);
                }
            }
        }
        Console.WriteLine($"Squares found: {result}");
    }

    // part 2
    // Hint used: Loop over pairs of trees instead of single trees
    // -> gives us one side
    // -> calculate where the other two must be and check
    // still same approach of looping through it and only looking forward
    public static int TryFindRotatedSquaresStartingAt(int start_row, int start_col, string[] matrix)
    {
        // starting from a # find the next # on the same line
        // get the distance and check the other two corners if they exist
        // -> repeat til line is done
        // -> multiple square can start from same #

        int squaresFound = 0;

        // loop through second tree candidates
        // have to be "right of" first tree
        // so >= row and > col

        for (int i = start_row; i < matrix.Length; i++)
        {
            for (int j = start_col + 1; j < matrix[i].Length; j++)
            {
                if (matrix[i][j] == '#')
                {
                    var dx = i - start_row;
                    var dy = j - start_col;

                    var thirdX = start_row - dy;
                    var thirdY = start_col + dx;

                    var fourthX = thirdX + dx;
                    var fourthY = thirdY + dy;

                    if (
                        InBoundsAndTree(thirdX, thirdY, matrix)
                        && InBoundsAndTree(fourthX, fourthY, matrix)
                    )
                    {
                        squaresFound += 1;
                    }
                }
            }
        }

        return squaresFound;
    }

    public static bool InBoundsAndTree(int i, int j, string[] matrix)
    {
        if (i < 0 || j < 0)
        {
            return false;
        }

        if (i >= matrix.Length || j >= matrix[i].Length)
        {
            return false;
        }

        return matrix[i][j] == '#';
    }

    // part 1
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
