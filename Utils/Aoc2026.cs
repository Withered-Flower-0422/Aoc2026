using Aoc2026.Solutions;
using Python.Runtime;

namespace Aoc2026.Utils;

public static class Aoc2026
{
    public static void Solve(ISolution[] days)
    {
        if (days.Any(day => day is Day11))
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
