using System.Text;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day02 : Solution
{
    private Dictionary<string, int> StepMap
    {
        get
        {
            if (field != null)
                return field;

            const string pattern = "roygbv";
            var stepMap = new Dictionary<string, int>();
            for (var i = 0; i < pattern.Length; i++)
            for (var j = 0; j < pattern.Length; j++)
                stepMap.Add($"{pattern[i]}{pattern[j]}", j > i ? j - i : pattern.Length - i + j);

            return field = stepMap;
        }
    }

    private int GetSteps(string instructions)
    {
        var steps = 0;
        var curPos = 'r';
        foreach (var instruction in instructions)
        {
            steps += StepMap[$"{curPos}{instruction}"];
            curPos = instruction;
        }
        return steps;
    }

    protected override string Part1(string input) => $"{GetSteps(input)}";

    protected override string Part2(string input)
    {
        const string pathWeight = "rvbgyo";
        StringBuilder sb = new();
        var counts = input.CountBy(c => c).ToDictionary();
        foreach (var p in pathWeight)
            if (counts.TryGetValue(p, out var i))
                sb.Append(p, i);

        return $"{GetSteps(sb.ToString())}";
    }
}
