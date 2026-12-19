using System.Numerics;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day09 : Solution<long>
{
    private readonly Dictionary<(int, int), HashSet<char>> _dirMap = new()
    {
        [(-1, 0)] = ['7', '|', 'F'],
        [(1, 0)] = ['J', '|', 'L'],
        [(0, -1)] = ['F', '-', 'L'],
        [(0, 1)] = ['J', '-', '7'],
    };

    private readonly Dictionary<char, int> _costMap = new()
    {
        ['|'] = 2,
        ['-'] = 3,
        ['F'] = 5,
        ['7'] = 7,
        ['L'] = 11,
        ['J'] = 13,
    };

    private readonly Dictionary<char, HashSet<Complex>> _dirs = new()
    {
        ['|'] = [-1, 1],
        ['-'] = [new(0, -1), new(0, 1)],
        ['F'] = [1, new(0, 1)],
        ['7'] = [1, new(0, -1)],
        ['L'] = [-1, new(0, 1)],
        ['J'] = [-1, new(0, -1)],
        ['.'] = [-1, 1, new(0, -1), new(0, 1)],
    };

    protected override long Part1(string input)
    {
        var mainboard = input
            .Split(Environment.NewLine)
            .Select(static line => line.ToArray())
            .ToArray();
        var row = mainboard.Length;
        var col = mainboard[0].Length;

        var changed = true;
        while (changed)
        {
            changed = false;
            for (var r = 0; r < row; r++)
            for (var c = 0; c < col; c++)
                if (mainboard[r][c] == '.' && Deduce(r, c, out mainboard[r][c]))
                    changed = true;
        }

        var costs = 0L;
        for (var r = 0; r < row; r++)
        for (var c = 0; c < col; c++)
            if (_costMap.TryGetValue(mainboard[r][c], out var cost))
                costs += (1 + r + 1000 * c) * cost;
        return costs;

        bool Deduce(int x, int y, out char c)
        {
            var trues = new List<(int, int)>();
            var falses = new List<(int, int)>();
            var unknowns = new List<(int, int)>();

            foreach (var ((dx, dy), chs) in _dirMap)
            {
                var nx = x + dx;
                var ny = y + dy;
                if (nx < 0 || nx >= row || ny < 0 || ny >= col)
                    falses.Add((-dx, -dy));
                else if (mainboard[nx][ny] == '.')
                    unknowns.Add((-dx, -dy));
                else
                    (chs.Contains(mainboard[nx][ny]) ? trues : falses).Add((-dx, -dy));
            }

            switch ((trues.Count, falses.Count))
            {
                case (2, _):
                    c = _dirMap[trues[0]].Intersect(_dirMap[trues[1]]).First();
                    return true;
                case (1, 2):
                    c = _dirMap[trues[0]].Intersect(_dirMap[unknowns[0]]).First();
                    return true;
                case (0, 2):
                    c = _dirMap[unknowns[0]].Intersect(_dirMap[unknowns[1]]).First();
                    return true;
                default:
                    c = '.';
                    return false;
            }
        }
    }

    protected override long Part2(string input)
    {
        var mainboard = input
            .Split(Environment.NewLine)
            .Select(static line => line.ToArray())
            .ToArray();
        var row = mainboard.Length;
        var col = mainboard[0].Length;

        return 0;
    }
}
