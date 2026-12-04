using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Aoc2026.Utils;

public abstract class Solution
{
    protected abstract string Part1(string input);
    protected abstract string Part2(string input);

    private string GetInput(bool example, [CallerFilePath] string filePath = "") =>
        File.ReadAllText(
            Path.Combine(
                Path.GetDirectoryName(Path.GetDirectoryName(filePath))!,
                "Inputs",
                GetType().Name,
                example ? "example.txt" : "puzzle.txt"
            )
        );

    private static string SafeAndTime(Func<string, string> func, string input)
    {
        try
        {
            var sw = Stopwatch.StartNew();
            var res = func(input);
            sw.Stop();
            return $"{res} ({sw.Elapsed.TotalMilliseconds} ms)";
        }
        catch (Exception e)
        {
            return $"{e}";
        }
    }

    public void Solve() =>
        Console.WriteLine(
            $"""
            {GetType().Name}:
                Part1:
                    example: {SafeAndTime(Part1, GetInput(true))}
                    puzzle: {SafeAndTime(Part1, GetInput(false))}
                Part2:
                    example: {SafeAndTime(Part2, GetInput(true))}
                    puzzle: {SafeAndTime(Part2, GetInput(false))}
            """
        );
}
