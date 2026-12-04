using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day04 : Solution
{
    private static int GetCost(string barcode)
    {
        outer:
        for (var cost = 1; cost <= barcode.Length; cost++)
        {
            char[][] chunks = [.. barcode.Chunk(cost)];

            var row = chunks.Length;
            var col = chunks[0].Length;
            var chars = new char[col];

            for (var c = 0; c < col; c++)
            for (var r = 0; r < row; r++)
                if (c < chunks[r].Length && chunks[r][c] != '?')
                    if (chars[c] == 0)
                        chars[c] = chunks[r][c];
                    else if (chars[c] != chunks[r][c])
                        continue outer;

            return cost;
        }

        throw new Exception("Can never reach here!");
    }

    protected override string Part1(string input) => $"{input.Split("\r\n").Sum(GetCost)}";

    protected override string Part2(string input) => $"{GetCost(input.Replace("\r\n", ""))}";
}
