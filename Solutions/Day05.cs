using System.Diagnostics;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day05 : Solution
{
    private static Func<int, int> CreateButton(string button) =>
        button[1..^1] switch
        {
            [var d] => c => c * 10 + (d - '0'),
            ['*', var d] => c => c * (d - '0'),
            ['/', var d] => c => c / (d - '0'),
            [var d1, '-', '>', var d2] => c => int.Parse($"{c}".Replace(d1, d2)),
            "oct" => c => int.Parse(Convert.ToString(c, 8)),
            "bksp" => c => c / 10,
            _ => throw new UnreachableException(),
        };

    protected override string Part1(string input)
    {
        const int maxRound = 3;
        var buttons = input.Split(' ').Select(CreateButton).ToArray();
        var res = new HashSet<int>();

        var q = new Queue<(int, int)>([(0, 0)]);
        while (q.Count > 0)
        {
            var (num, round) = q.Dequeue();
            if (res.Contains(num) || round > maxRound)
                continue;
            res.Add(num);

            foreach (var btn in buttons)
                q.Enqueue((btn(num), round + 1));
        }

        return $"{res.Sum()}";
    }

    protected override string Part2(string input)
    {
        const int maxResult = 10000;
        var buttons = input.Split(' ').Select(CreateButton).ToArray();
        var res = new HashSet<int>();

        var q = new Queue<int>([0]);
        while (q.Count > 0)
        {
            var num = q.Dequeue();
            if (res.Contains(num))
                continue;
            res.Add(num);

            foreach (var btn in buttons)
            {
                var r = btn(num);
                if (r < maxResult)
                    q.Enqueue(r);
            }
        }

        return $"{res.Sum()}";
    }
}
