using AoC26.Core;

namespace AoC26.Solutions;

public class Day09 : ISolution
{
    public string Title => "Day 9: Peaceful Parlor";

    // Each pipe piece: the two directions it connects, and what it is worth
    private static readonly Dictionary<char, Piece> Pieces = new()
    {
        ['|'] = new([Direction.Up, Direction.Down], 2),
        ['-'] = new([Direction.Left, Direction.Right], 3),
        ['F'] = new([Direction.Right, Direction.Down], 5),
        ['7'] = new([Direction.Left, Direction.Down], 7),
        ['L'] = new([Direction.Up, Direction.Right], 11),
        ['J'] = new([Direction.Up, Direction.Left], 13),
    };

    // Implementation for Part 1
    public string SolvePart1(string input)
    {
        var grid = input.Grid();
        FillIn(grid, grid.FindAll('.'));

        return Score(grid).ToString();
    }

    // Implementation for Part 2
    public string SolvePart2(string input)
    {
        var grid = input.Grid();

        // The loop has to pass every cell that isn't a #
        var cells = grid.Points.Count(position => grid[position] != '#');

        if (!Solve(grid, grid.FindAll('.'), cells)) throw new InvalidOperationException("No filling of the dots makes one closed loop.");

        return Score(grid).ToString();
    }

    // Rows count 1, 2, 3, … from the top, columns add 0, 1000, 2000, … from the left
    private static long Score(Grid grid)
    {
        long total = 0;

        foreach (var position in grid.Points)
        {
            var symbol = grid[position];
            if (!Pieces.ContainsKey(symbol)) continue;

            total += Pieces[symbol].Value * (position.Y + 1 + position.X * 1000L);
        }

        return total;
    }

    // Settles what's forced, then guesses at the dot with the fewest options; undoes everything when no guess works
    private static bool Solve(Grid grid, List<Point> dotsToCheck, int cells)
    {
        var forced = FillIn(grid, dotsToCheck);

        if (ClosesSmallLoop(grid, forced, cells))
        {
            Undo(grid, forced);
            return false;
        }

        var dots = grid.FindAll('.');

        // Every loop was checked when it closed, so with no dots left the pipes form the one loop
        if (dots.Count == 0) return true;

        // A dot with no options means a dead end: the loop below then doesn't run
        var (position, options) = dots.Select(dot => (dot, Options(grid, dot))).MinBy(pair => pair.Item2.Count);

        foreach (var piece in options)
        {
            grid[position] = piece;

            if (!ClosesSmallLoop(grid, [position], cells) && Solve(grid, NeighbourDots(grid, position), cells)) return true;

            grid[position] = '.';
        }

        Undo(grid, forced);
        return false;
    }

    private static List<char> Options(Grid grid, Point position)
    {
        return [.. Pieces.Keys.Where(piece => Fits(grid, position, piece))];
    }

    private static List<Point> NeighbourDots(Grid grid, Point position)
    {
        return [.. Direction.All.Select(direction => position + direction).Where(neighbour => grid.Is(neighbour, '.'))];
    }

    private static void Undo(Grid grid, List<Point> positions)
    {
        foreach (var position in positions)
        {
            grid[position] = '.';
        }
    }

    // A loop that closes without passing every cell can never become the one loop
    private static bool ClosesSmallLoop(Grid grid, List<Point> changed, int cells)
    {
        HashSet<Point> walked = [];

        foreach (var position in changed)
        {
            // Already passed by an earlier walk, so it's on the same path
            if (walked.Contains(position)) continue;

            var length = LoopLength(grid, position, walked);

            if (length > 0 && length < cells) return true;
        }

        return false;
    }

    // The length of the loop through start, or 0 when the path runs into a dot and isn't closed yet
    private static int LoopLength(Grid grid, Point start, HashSet<Point> walked)
    {
        walked.Add(start);

        var previous = start;
        var current = start + Pieces[grid[start]].Ends[0];
        var length = 1;

        while (current != start)
        {
            if (grid[current] == '.') return 0;

            walked.Add(current);

            var next = Pieces[grid[current]].Ends.Select(end => current + end).First(point => point != previous);

            previous = current;
            current = next;
            length++;
        }

        return length;
    }

    // Replaces every dot that has exactly one fitting piece, spreading from the given dots; returns what it replaced
    private static List<Point> FillIn(Grid grid, List<Point> starts)
    {
        List<Point> changed = [];
        var queue = new Queue<Point>(starts);

        while (queue.Count > 0)
        {
            var position = queue.Dequeue();

            // Already replaced after it was queued
            if (grid[position] != '.') continue;

            var fitting = Options(grid, position);
            if (fitting.Count != 1) continue;

            grid[position] = fitting[0];
            changed.Add(position);

            foreach (var neighbour in NeighbourDots(grid, position))
            {
                queue.Enqueue(neighbour);
            }
        }

        return changed;
    }

    // Next to a dot anything goes; otherwise the piece has an end there exactly when the neighbour points back
    private static bool Fits(Grid grid, Point position, char piece)
    {
        var ends = Pieces[piece].Ends;

        foreach (var direction in Direction.All)
        {
            var neighbour = position + direction;

            if (grid.Is(neighbour, '.')) continue;

            if (ends.Contains(direction) != PointsBack(grid, neighbour, direction)) return false;
        }

        return true;
    }

    // The edge and # never point back
    private static bool PointsBack(Grid grid, Point neighbour, Point direction)
    {
        if (!grid.Contains(neighbour)) return false;

        return Pieces.TryGetValue(grid[neighbour], out var other) && other.Ends.Contains(-direction);
    }

    private record Piece(Point[] Ends, long Value);
}
