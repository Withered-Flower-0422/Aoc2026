using System.Diagnostics;
using System.Text.RegularExpressions;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public partial class Day05 : Solution
{
    [GeneratedRegex(@"^\[(\d)\]$")]
    private static partial Regex AddDigitReg { get; }

    [GeneratedRegex(@"^\[\*(\d)\]$")]
    private static partial Regex MulReg { get; }

    [GeneratedRegex(@"^\[/(\d)\]$")]
    private static partial Regex DivReg { get; }

    [GeneratedRegex(@"^\[(\d)->(\d)\]$")]
    private static partial Regex ReplaceReg { get; }

    [GeneratedRegex(@"^\[oct\]$")]
    private static partial Regex OctReg { get; }

    [GeneratedRegex(@"^\[bksp\]$")]
    private static partial Regex BkspReg { get; }

    private static readonly Dictionary<Regex, Func<Match, Func<int, int>>> _regMap = new()
    {
        [AddDigitReg] = match => current => current * 10 + int.Parse(match.Groups[1].Value),
        [MulReg] = match => current => current * int.Parse(match.Groups[1].Value),
        [DivReg] = match => current => current / int.Parse(match.Groups[1].Value),
        [ReplaceReg] = match =>
            current =>
                int.Parse($"{current}".Replace(match.Groups[1].Value, match.Groups[2].Value)),
        [OctReg] = match => current => int.Parse(Convert.ToString(current, 8)),
        [BkspReg] = match => current => current / 10,
    };

    private static Func<int, int> CreateButton(string button)
    {
        foreach (var (reg, func) in _regMap)
            if (reg.Match(button) is { Success: true } match)
                return func(match);

        throw new UnreachableException();
    }

    protected override string Part1(string input)
    {
        const int maxRound = 3;
        var buttons = input.Split(" ").Select(CreateButton).ToArray();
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
        var buttons = input.Split(" ").Select(CreateButton).ToArray();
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
                if (r < 10000)
                    q.Enqueue(r);
            }
        }

        return $"{res.Sum()}";
    }
}
