using System.Diagnostics.CodeAnalysis;
using Aoc2026.Utils;
using Python.Runtime;

namespace Aoc2026.Solutions;

public class Day11 : Solution
{
    protected override string Part1(string input)
    {
        using PyModule scope = Py.CreateScope();
        scope.Set("inputs", input.ToPython());
        scope.Exec(
            """
            acc = 2026
            for ins in inputs.splitlines():
                if "if" in ins:
                    ins += " else acc"
                exec(ins)
            """
        );
        return $"{scope.Get<int>("acc")}";
    }

    protected override string Part2(string input)
    {
        var ranges = new List<(long, long)>([(2026, 2026)]);

        foreach (var e in input.Split(Environment.NewLine).Reverse())
        {
            var tokens = e.Split(' ');
            var op = tokens[3][0];
            var n = long.Parse(tokens[op == '-' ? 2 : 4]);
            var cond = ' ';
            var condVal = 0L;
            if (tokens.Length > 5)
            {
                cond = tokens[7][0];
                condVal = long.Parse(tokens[8]);
            }

            var newRanges = new List<(long, long)>();
            foreach (var range in ranges)
            {
                var (low, high) = range;
                var (newLow, newHigh) = op == '+' ? (low - n, high - n) : (n - high, n - low);

                if (cond == ' ')
                {
                    newRanges.Add((newLow, newHigh));
                }
                else
                {
                    if (cond == '<')
                    {
                        low = Math.Max(low, condVal);
                        newHigh = Math.Min(newHigh, condVal - 1);
                    }
                    else if (cond == '>')
                    {
                        high = Math.Min(high, condVal);
                        newLow = Math.Max(newLow, condVal + 1);
                    }

                    if (low <= high)
                        newRanges.Add((low, high));

                    if (newLow <= newHigh)
                        newRanges.Add((newLow, newHigh));
                }
            }
            newRanges.Sort((r1, r2) => (int)(r1.Item1 - r2.Item1));

            ranges.Clear();
            (long, long) r1 = newRanges[0];
            for (var i = 1; i < newRanges.Count; i++)
            {
                var r2 = newRanges[i];

                if (TryMerge(r1, r2, out var m))
                {
                    r1 = m.Value;
                }
                else
                {
                    ranges.Add(r1);
                    r1 = r2;
                }
            }
            ranges.Add(r1);
        }

        return $"{ranges.Sum(r => r.Item2 - r.Item1 + 1)}";

        static bool TryMerge(
            (long, long) r1,
            (long, long) r2,
            [NotNullWhen(true)] out (long, long)? r
        )
        {
            (long, long) left;
            (long, long) right;

            if (r1.Item1 < r2.Item1)
            {
                left = r1;
                right = r2;
            }
            else
            {
                left = r2;
                right = r1;
            }

            if (left.Item2 < right.Item1 - 1)
            {
                r = null;
                return false;
            }
            else
            {
                r = (left.Item1, Math.Max(left.Item2, right.Item2));
                return true;
            }
        }
    }

    /// <summary>
    /// The numbers are too many to be stored in <c>HashSet</c>; <b>not feasible</b>.
    /// </summary>
    /// <param name="input">The puzzle input.</param>
    /// <returns>The answer of the puzzle.</returns>
    [Obsolete]
    private string FirstTryForPart2(string input)
    {
        var res = new HashSet<long>() { 2026 };

        foreach (var e in input.Split(Environment.NewLine).Reverse())
        {
            var exp = e[6..];

            var newRes = new HashSet<long>();
            foreach (var n in res)
            {
                if (exp.Contains(" if "))
                {
                    var exps = exp.Split(" if ");

                    var newN = GetNeededNumber(exps[0], n);
                    if (!IsTrueWithNumber(exps[1], n))
                        newRes.Add(n);
                    if (IsTrueWithNumber(exps[1], newN))
                        newRes.Add(newN);
                }
                else
                    newRes.Add(GetNeededNumber(exp, n));
            }
            res = newRes;
        }

        return $"{res.Count}";

        static bool IsTrueWithNumber(string exp, long n) =>
            exp.StartsWith("acc > ")
                ? n > long.Parse(exp.Trim("acc > "))
                : n < long.Parse(exp.Trim("acc < "));

        static long GetNeededNumber(string exp, long n) =>
            exp.StartsWith("acc + ")
                ? n - long.Parse(exp.Trim("acc + "))
                : long.Parse(exp.Trim(" - acc")) - n;
    }
}
