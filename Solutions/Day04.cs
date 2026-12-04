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

            char curChar;
            for (var c = 0; c < chunks[0].Length; c++)
            {
                curChar = '\0';
                for (var r = 0; r < chunks.Length; r++)
                    if (c < chunks[r].Length && chunks[r][c] != '?')
                        if (curChar == '\0')
                            curChar = chunks[r][c];
                        else if (curChar != chunks[r][c])
                            continue outer;
            }

            return cost;
        }

        throw new Exception("Can never reach here!");
    }

    protected override string Part1(string input) => $"{input.Split("\r\n").Sum(GetCost)}";

    protected override string Part2(string input) => $"{GetCost(input.Replace("\r\n", ""))}";
}
