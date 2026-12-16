using System.Text;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day08 : Solution<string>
{
    private static (string, int, int) ParseInput(string input)
    {
        var data = input
            .Split(Environment.NewLine)
            .Select(static line => line.Split(": ")[1])
            .ToArray();
        return (data[0], int.Parse(data[1]) - 1, int.Parse(data[2]));
    }

    private static int FindOriginalIndex(int originalLength, long currentIndex)
    {
        if (currentIndex < originalLength)
            return (int)currentIndex;

        var n = currentIndex - originalLength;
        var t = (long)((Math.Sqrt(8 * n + 1) - 1) / 2);
        var a = (t + 1) * (t + 2) / 2 - n - 1;
        return FindOriginalIndex(originalLength, t + a);
    }

    private static string GetPassword(string seed, long start, int length)
    {
        StringBuilder sb = new();
        for (var i = 0; i < length; i++)
            sb.Append(seed[FindOriginalIndex(seed.Length, start + i)]);
        return sb.ToString();
    }

    protected override string Part1(string input)
    {
        var (seed, start, length) = ParseInput(input);
        return GetPassword(seed, start, length);
    }

    protected override string Part2(string input)
    {
        var (seed, start, length) = ParseInput(input);
        return GetPassword(seed, start + 100000000000000, length);
    }
}
