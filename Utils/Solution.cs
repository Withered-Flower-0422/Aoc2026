using System.Diagnostics;
using System.Runtime.CompilerServices;
using Python.Runtime;

namespace Aoc2026.Utils;

public interface IPythonNeeded;

public interface ISolution
{
    public void Solve();

    public static void Solve(ISolution[] days)
    {
        if (days.Any(day => day is IPythonNeeded))
        {
            Runtime.PythonDLL = File.ReadAllText("PythonDLLPath.txt");
            PythonEngine.Initialize();
            using (Py.GIL())
            {
                _Solve();
            }
            PythonEngine.Shutdown();
        }
        else
        {
            _Solve();
        }

        void _Solve()
        {
            foreach (var day in days)
                day.Solve();
        }
    }
}

public abstract class Solution<T> : ISolution
{
    protected abstract T Part1(string input);
    protected abstract T Part2(string input);

    private string GetInput(bool example, [CallerFilePath] string filePath = "") =>
        File.ReadAllText(
            Path.Combine(
                Path.GetDirectoryName(Path.GetDirectoryName(filePath))!,
                "Inputs",
                GetType().Name,
                example ? "example.txt" : "puzzle.txt"
            )
        );

    private static string SafeAndTime(Func<string, T> func, string input)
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
