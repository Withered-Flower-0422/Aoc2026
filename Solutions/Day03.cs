using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day03 : Solution
{
    protected override string Part1(string input)
    {
        var grid = input.Split('\n');
        var len = grid.Length;

        var count = 0;
        for (var i = 0; i < len; i++)
        for (var j = 0; j < len; j++)
            if (grid[i][j] == '#')
                for (var k = j + 1; k < len; k++)
                    if (
                        grid[i][k] == '#'
                        && i + k - j < len
                        && grid[i + k - j][j] == '#'
                        && grid[i + k - j][k] == '#'
                    )
                        count++;

        return $"{count}";
    }

    protected override string Part2(string input)
    {
        var hashes = new List<(int, int)>();
        var squares = new HashSet<((int, int), (int, int), (int, int), (int, int))>();

        var grid = input.Split('\n');
        var len = grid.Length;

        for (var i = 0; i < len; i++)
        for (var j = 0; j < len; j++)
            if (grid[i][j] == '#')
                hashes.Add((i, j));

        var hashesSet = new HashSet<(int, int)>(hashes);

        static ((int, int), (int, int), (int, int), (int, int)) GetOrderedSquare(
            (int, int) a,
            (int, int) b,
            (int, int) c,
            (int, int) d
        )
        {
            List<(int, int)> x = [a, b, c, d];
            x.Sort(
                (a, b) =>
                {
                    var (xa, ya) = a;
                    var (xb, yb) = b;
                    return xa == xb ? yb - ya : xb - xa;
                }
            );
            return (x[0], x[1], x[2], x[3]);
        }

        void AddValidSquare((int, int) a, (int, int) b, (int, int) c, (int, int) d)
        {
            if (
                hashesSet.Contains(a)
                && hashesSet.Contains(b)
                && hashesSet.Contains(c)
                && hashesSet.Contains(d)
            )
                squares.Add(GetOrderedSquare(a, b, c, d));
        }

        for (var i = 0; i < hashes.Count; i++)
        {
            var a = hashes[i];
            var (xa, ya) = a;

            for (var j = i + 1; j < hashes.Count; j++)
            {
                var b = hashes[j];
                var (xb, yb) = b;

                var diffX = xb - xa;
                var diffY = yb - ya;

                AddValidSquare(a, b, (xa - diffY, ya + diffX), (xb - diffY, yb + diffX));
                AddValidSquare(a, b, (xa + diffY, ya - diffX), (xb + diffY, yb - diffX));
            }
        }

        return $"{squares.Count}";
    }
}
