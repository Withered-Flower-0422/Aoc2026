using System.Text.RegularExpressions;
using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public partial class Day07 : Solution<string>
{
    private class Location
    {
        public (int, int)? Coord { get; set; } = null;

        public HashSet<(int, int, string)> Offsets { get; } = [];

        public HashSet<(string, string)> Betweens { get; } = [];
    }

    [GeneratedRegex(@"^([A-Z]+) is at (\d+),(\d+)$")]
    private static partial Regex LocationReg { get; }

    [GeneratedRegex(@"^([A-Z]+) is ([+-]\d+),([+-]\d+) from ([A-Z]+)$")]
    private static partial Regex OffsetLocationReg { get; }

    [GeneratedRegex(@"^([A-Z]+) is between ([A-Z]+) and ([A-Z]+)$")]
    private static partial Regex BetweenLocationReg { get; }

    private static Dictionary<string, Location> GetLocations(string instructions)
    {
        var locations = new Dictionary<string, Location>();

        foreach (var ins in instructions.Split(Environment.NewLine))
        {
            if (LocationReg.Match(ins) is { Success: true } m1)
            {
                var name = m1.Groups[1].Value;
                var x = int.Parse(m1.Groups[2].Value);
                var y = int.Parse(m1.Groups[3].Value);

                if (locations.TryGetValue(name, out var loc))
                    loc.Coord = (x, y);
                else
                    locations.Add(name, new() { Coord = (x, y) });
            }
            else if (OffsetLocationReg.Match(ins) is { Success: true } m2)
            {
                var name = m2.Groups[1].Value;
                var x = int.Parse(m2.Groups[2].Value);
                var y = int.Parse(m2.Groups[3].Value);
                var d = m2.Groups[4].Value;

                if (locations.TryGetValue(name, out var loc))
                    loc.Offsets.Add((x, y, d));
                else
                {
                    var newLoc = new Location();
                    newLoc.Offsets.Add((x, y, d));
                    locations.Add(name, newLoc);
                }

                if (!locations.ContainsKey(d))
                    locations.Add(d, new());
            }
            else if (BetweenLocationReg.Match(ins) is { Success: true } m3)
            {
                var name = m3.Groups[1].Value;
                var d1 = m3.Groups[2].Value;
                var d2 = m3.Groups[3].Value;

                if (locations.TryGetValue(name, out var loc))
                    loc.Betweens.Add((d1, d2));
                else
                {
                    var newLoc = new Location();
                    newLoc.Betweens.Add((d1, d2));
                    locations.Add(name, newLoc);
                }

                if (!locations.ContainsKey(d1))
                    locations.Add(d1, new());
                if (!locations.ContainsKey(d2))
                    locations.Add(d2, new());
            }
        }

        return locations;
    }

    private static (int, int)? Find(Dictionary<string, Location> locations, string target)
    {
        if (!locations.TryGetValue(target, out var targetLoc))
            return null;

        while (targetLoc.Coord == null)
        {
            outer:
            foreach (var (name, loc) in locations)
            {
                if (loc.Coord == null)
                {
                    foreach (var (ox, oy, d) in loc.Offsets)
                    {
                        var dCoord = locations[d].Coord;
                        if (dCoord != null)
                        {
                            var (dx, dy) = dCoord.Value;
                            loc.Coord = (ox + dx, oy + dy);
                            continue outer;
                        }
                    }

                    foreach (var (d1, d2) in loc.Betweens)
                    {
                        var d1Coord = locations[d1].Coord;
                        var d2Coord = locations[d2].Coord;
                        if (d1Coord != null && d2Coord != null)
                        {
                            var (d1x, d1y) = d1Coord.Value;
                            var (d2x, d2y) = d2Coord.Value;
                            loc.Coord = ((d1x + d2x) / 2, (d1y + d2y) / 2);
                            continue outer;
                        }
                    }
                }
                else
                {
                    var (x, y) = loc.Coord.Value;

                    foreach (var (ox, oy, d) in loc.Offsets)
                        locations[d].Coord ??= (x - ox, y - oy);

                    foreach (var (d1, d2) in loc.Betweens)
                    {
                        var d1Loc = locations[d1];
                        var d2Loc = locations[d2];
                        if (d1Loc.Coord != null)
                        {
                            var (d1x, d1y) = d1Loc.Coord.Value;
                            d2Loc.Coord ??= (x * 2 - d1x, y * 2 - d1y);
                        }
                        if (d2Loc.Coord != null)
                        {
                            var (d2x, d2y) = d2Loc.Coord.Value;
                            d1Loc.Coord ??= (x * 2 - d2x, y * 2 - d2y);
                        }
                    }
                }
            }
        }

        return targetLoc.Coord;
    }

    protected override string Part1(string input)
    {
        var (x, y) = Find(GetLocations(input), "SHOVEL")!.Value;
        return $"{x},{y}";
    }

    protected override string Part2(string input)
    {
        // var (x, y) = Find(GetLocations(input), "X")!.Value;
        // return $"{x},{y}";

        throw new NotImplementedException();
    }
}
