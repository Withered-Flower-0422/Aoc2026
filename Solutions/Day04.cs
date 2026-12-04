using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day04 : Solution
{
    private static int GetCost(string barcode)
    {
        outer:
        for (var i = 1; i <= barcode.Length; i++)
        {
           char[][] chunks = [.. barcode.Chunk(i)];

            var row = chunks.Length;
            var col = chunks[0].Length;
            var sets = new HashSet<char>[col];

            for (var a = 0; a < col; a++)
            {
                sets[a] = [];
                for (var b = 0; b < row; b++)
                    if (a < chunks[b].Length && chunks[b][a] != '?')
                    {
                        sets[a].Add(chunks[b][a]);
                        if (sets[a].Count > 1)
                            continue outer;
                    }
            }

            return i;
        }

        throw new Exception("Can never reach here!");
    }

    protected override string Part1(string input) => $"{input.Split("\r\n").Sum(GetCost)}";

    protected override string Part2(string input) => $"{GetCost(input.Replace("\r\n", ""))}";
}
