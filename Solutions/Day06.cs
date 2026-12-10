using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day06 : Solution
{
    private static Dictionary<int, HashSet<int>> PlotLights(string[] instructions)
    {
        var res = new Dictionary<int, HashSet<int>>();

        foreach (var ins in instructions)
        {
            var connects = ins.Split('-');
            var light = int.Parse(connects[0]);
            foreach (var l in connects[1].Split(',').Select(int.Parse))
                AddLight(light, l);
        }

        return res;

        void AddLight(int light1, int light2)
        {
            if (res.TryGetValue(light1, out var lightsTo1))
            {
                if (lightsTo1.Contains(light2))
                    return;
                lightsTo1.Add(light2);
            }
            else
            {
                res.Add(light1, [light2]);
            }
            AddLight(light2, light1);
        }
    }

    protected override string Part1(string input)
    {
        var lights = PlotLights(input.Split(Environment.NewLine));
        var cleared = new HashSet<int>();

        while (cleared.Count != lights.Count - 1)
        {
            var towSideLights = new HashSet<int>();

            foreach (var (l, ls) in lights)
                if (ls.Except(cleared).Count() == 2)
                    towSideLights.Add(l);

            cleared.UnionWith(towSideLights);
            foreach (var l in towSideLights)
                cleared.UnionWith(lights[l]);
        }

        return $"{lights.Keys.Except(cleared).First()}";
    }

    protected override string Part2(string input)
    {
        // var lights = PlotLights(input.Split(Environment.NewLine));
        // var n = (int)Math.Sqrt(lights.Count);
        // var layer = 0;

        throw new NotImplementedException();
    }
}
