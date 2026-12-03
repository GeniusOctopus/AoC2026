namespace AoC2026.Day03;

internal static class Day03
{
    internal static void Solve()
    {
        var input = File.ReadAllLines("Day03/input.txt");
        var corners = new HashSet<Corner>();

        for (int y = 0; y < input.Length; y++)
        for (int x = 0; x < input[y].Length; x++)
            if (input[y][x] == '#')
                corners.Add(new(x, y));

        // Part 1
        Console.WriteLine(CountSquares(corners, false));
        // Part 2
        Console.WriteLine(CountSquares(corners, true));
    }

    private static int CountSquares(HashSet<Corner> corners, bool allowRotation)
    {
        var cornerList = corners.ToList();
        var squares = new HashSet<Square>();

        for (int j = 0; j < cornerList.Count - 1; j++)
            for (int i = j + 1; i < cornerList.Count; i++)
            {
                Corner a = cornerList[j];
                Corner b = cornerList[i];
                int dx = b.x - a.x;
                int dy = b.y - a.y;
    
                // For the trivial 90-degree case every other rotation is filtered out
                if (!allowRotation && dy != 0)
                    continue;
    
                // Span square to the below right corner
                Corner c = new(b.x - dy, b.y + dx);
                Corner d = new(a.x - dy, a.y + dx);
    
                if (corners.Contains(c) && corners.Contains(d))
                    squares.Add(new(a, b, c, d));
    
                // Span square to the above left corner
                c = new(b.x + dy, b.y - dx);
                d = new(a.x + dy, a.y - dx);
    
                if (corners.Contains(c) && corners.Contains(d))
                    squares.Add(new(a, b, c, d));
            }

        return squares.Count;
    }

    private record struct Corner(int x, int y);

    private readonly record struct Square(Corner a, Corner b, Corner c, Corner d)
    {
        public bool Equals(Square other) =>
            other.Has(a) && other.Has(b) && other.Has(c) && other.Has(d);

        private bool Has(Corner x) =>
            x.Equals(a) || x.Equals(b) || x.Equals(c) || x.Equals(d);

        public override int GetHashCode() =>
            unchecked(a.GetHashCode() + b.GetHashCode() + c.GetHashCode() + d.GetHashCode());
    };
}