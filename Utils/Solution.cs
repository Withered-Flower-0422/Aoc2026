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

    private static string Safe(Func<string, string> func, string input)
    {
        try
        {
            return func(input);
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
                    example: {Safe(Part1, GetInput(true))}
                    puzzle: {Safe(Part1, GetInput(false))}
                Part2:
                    example: {Safe(Part2, GetInput(true))}
                    puzzle: {Safe(Part2, GetInput(false))}
            """
        );
}
