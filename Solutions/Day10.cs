using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day10 : Solution
{
    private static readonly HashSet<(int, int)> _dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    private static (int, int, Dictionary<(int, int), (int, int)>) GetAreaInfo(string[] area)
    {
        var row = area.Length;
        var col = area[0].Length;

        var robots = new List<(int, int)>();
        var shelters = new List<(int, int)>();

        for (var r = 0; r < row; r++)
        for (var c = 0; c < col; c++)
            if (area[r][c] == '@')
                robots.Add((r, c));
            else if (area[r][c] == 'S')
                shelters.Add((r, c));

        var rs = new Dictionary<(int, int), (int, int)>();
        for (var i = 0; i < robots.Count; i++)
            rs.Add(robots[i], shelters[i]);

        return (row, col, rs);
    }

    protected override string Part1(string input)
    {
        var res = 1L;
        foreach (var area in input.Split(Environment.NewLine + Environment.NewLine))
            res *= GetInstructions(area.Split(Environment.NewLine));
        return $"{res}";

        static int GetInstructions(string[] area)
        {
            var (row, col, robots) = GetAreaInfo(area);
            return robots.Sum(GetInstruction);

            int GetInstruction(KeyValuePair<(int, int), (int, int)> rs)
            {
                var (start, end) = rs;

                var seen = new HashSet<(int, int)>();
                var q = new Queue<((int, int), int)>([(start, 0)]);
                while (true)
                {
                    var (cur, step) = q.Dequeue();
                    if (cur == end)
                        return step;
                    seen.Add(cur);

                    var (x, y) = cur;
                    foreach (var (dx, dy) in _dirs)
                    {
                        var nx = x + dx;
                        var ny = y + dy;
                        if (area[nx][ny] != '#' && !seen.Contains((nx, ny)))
                            q.Enqueue(((nx, ny), step + 1));
                    }
                }
            }
        }
    }

    protected override string Part2(string input)
    {
        var res = 1L;
        foreach (var area in input.Split(Environment.NewLine + Environment.NewLine))
            res *= GetInstruction(area.Split(Environment.NewLine));
        return $"{res}";

        static int GetInstruction(string[] area)
        {
            var (row, col, robots) = GetAreaInfo(area);
            var starts = robots.Keys.ToArray();
            var ends = robots.Values.ToArray();
            var len = starts.Length;

            var seen = new HashSet<string>();
            var q = new Queue<((int, int)[], int, string)>([(starts, 0, string.Join("", starts))]);
            while (true)
            {
                var (curs, step, cursStr) = q.Dequeue();
                var allShelter = true;
                for (var i = 0; i < len; i++)
                    if (curs[i] != ends[i])
                    {
                        allShelter = false;
                        break;
                    }
                if (allShelter)
                {
                    Console.WriteLine(step);
                    return step;
                }
                seen.Add(cursStr);

                if (seen.Count % 200000 == 0)
                {
                    Console.WriteLine(seen.Count);
                }

                foreach (var (dx, dy) in _dirs)
                {
                    var next = new (int, int)[len];
                    for (var i = 0; i < len; i++)
                    {
                        var (x, y) = curs[i];
                        var nx = x + dx;
                        var ny = y + dy;
                        next[i] = area[nx][ny] == '#' ? (x, y) : (nx, ny);
                    }

                    var nStr = string.Join("", next);
                    if (!seen.Contains(nStr))
                        q.Enqueue((next, step + 1, nStr));
                }
            }
        }
    }
}
