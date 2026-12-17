using Aoc2026.Utils;
using static System.Environment;
using static Aoc2026.Solutions.Day12.Room.Mundane.Side;

namespace Aoc2026.Solutions;

public class Day12 : Solution<string>
{
    public class Room(string[] rec, string[] mun)
    {
        public Recursive Rec { get; } = new(rec);
        public Mundane Mun { get; } = new(mun);

        public abstract class BaseRoom<T>(string[] template)
        {
            public int Size { get; protected set; } = template.Length;
            public T Room { get; protected set; } = default!;
        }

        public class Recursive : BaseRoom<char[,]>
        {
            public Recursive(string[] recursive)
                : base(recursive)
            {
                Room = new char[Size, Size];
                for (var i = 0; i < Size; i++)
                for (var j = 0; j < Size; j++)
                    Room[i, j] = recursive[i][j];
            }
        }

        public class Mundane : BaseRoom<bool[,]>
        {
            public enum Side
            {
                North,
                East,
                West,
                South,
            }

            public Dictionary<Side, (int, int)> DoorsCoord { get; }

            private static readonly HashSet<(int, int)> _dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];
            private readonly Dictionary<(Side, Side), int> _minCost = [];
            public int this[Side from, Side to] =>
                _minCost.TryGetValue((from, to), out var cost)
                    ? cost
                    : _minCost[(to, from)] = _minCost[(from, to)] =
                        GetMinCost(DoorsCoord[from], DoorsCoord[to]);

            public Mundane(string[] recursive)
                : base(recursive)
            {
                var maxSize = Size - 1;
                var midSize = maxSize / 2;
                DoorsCoord = new()
                {
                    [North] = (0, midSize),
                    [South] = (maxSize, midSize),
                    [West] = (midSize, 0),
                    [East] = (midSize, maxSize),
                };

                Room = new bool[Size, Size];
                for (var i = 0; i < Size; i++)
                for (var j = 0; j < Size; j++)
                    Room[i, j] = recursive[i][j] == '.';
            }

            private int GetMinCost((int, int) from, (int, int) to)
            {
                var seen = new HashSet<(int, int)>();
                var q = new Queue<((int, int), int)>([(from, 0)]);
                while (q.Count > 0)
                {
                    var (cur, step) = q.Dequeue();
                    if (cur == to)
                        return step;
                    seen.Add(cur);

                    var (x, y) = cur;
                    foreach (var (dx, dy) in _dirs)
                    {
                        var nx = x + dx;
                        var ny = y + dy;
                        if (IsValidCoord(nx, ny) && Room[nx, ny] && !seen.Contains((nx, ny)))
                            q.Enqueue(((nx, ny), step + 1));
                    }
                }
                return -1;

                bool IsValidCoord(int x, int y) => x >= 0 && x < Size && y >= 0 && y < Size;
            }
        }
    }

    private long Part1(Dictionary<char, Room> schematic)
    {
        foreach (var (name, room) in schematic)
        {
            var x = room.Mun[East, West];
            Console.WriteLine($"{name}: {x}");
        }
        return 0;
    }

    private static Dictionary<char, Room> ParseSchematic(string input)
    {
        var res = new Dictionary<char, Room>();
        foreach (var room in input.Split(NewLine + NewLine + NewLine))
        {
            var data = room.Split(NewLine + NewLine);
            res[data[0][6]] = new(data[1].Split(NewLine), data[2].Split(NewLine));
        }
        return res;
    }

    protected override string Part1(string input) => Part1(ParseSchematic(input)).ToString();

    protected override string Part2(string input) => "Happy Advent of Code 2026!";
}
