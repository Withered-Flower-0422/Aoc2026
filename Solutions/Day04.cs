using System.Diagnostics;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day04 : Solution
{
    private static int GetCost(string barcode)
    {
        outer:
        for (var cost = 1; cost <= barcode.Length; cost++)
        {
            for (var c = 0; c < cost; c++)
            {
                var curChar = '\0';
                for (var i = c; i < barcode.Length; i += cost)
                    if (barcode[i] != '?')
                        if (curChar == '\0')
                            curChar = barcode[i];
                        else if (curChar != barcode[i])
                            continue outer;
            }
            return cost;
        }
        throw new UnreachableException();
    }

    protected override string Part1(string input) => $"{input.Split(Environment.NewLine).Sum(GetCost)}";

    protected override string Part2(string input) => $"{GetCost(input.Replace(Environment.NewLine, ""))}";
}
