using Aoc2026.Utils;
using static System.Environment;

namespace Aoc2026.Solutions;

public class Day12 : Solution<string>
{
    private class Room(string[] rec, string[] mun)
    {
        private static readonly HashSet<(int, int)> _dirs = [(1, 0), (-1, 0), (0, 1), (0, -1)];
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
            public long[,] MinCosts { get; } = new long[4, 4];

            public Mundane(string[] recursive)
                : base(recursive)
            {
                var maxSize = Size - 1;
                var midSize = maxSize / 2;
                (int, int)[] doorsCoord =
                [
                    (0, midSize),
                    (midSize, maxSize),
                    (maxSize, midSize),
                    (midSize, 0),
                ];

                Room = new bool[Size, Size];
                for (var i = 0; i < Size; i++)
                for (var j = 0; j < Size; j++)
                    Room[i, j] = recursive[i][j] == '.';

                for (var i = 0; i < 3; i++)
                for (var j = i + 1; j < 4; j++)
                    MinCosts[j, i] = MinCosts[i, j] = GetMinCost(doorsCoord[i], doorsCoord[j]);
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

    private static long Part1(Dictionary<char, Room> schematic)
    {
        var currentLevel = new Dictionary<char, long[,]>();
        foreach (var (name, room) in schematic)
            currentLevel[name] = room.Mun.MinCosts;

        for (var depth = 0; depth <= 8; depth++)
        {
            var nextLevel = new Dictionary<char, long[,]>();
            foreach (var (name, room) in schematic)
                nextLevel[name] = GetNextCosts(room, currentLevel);
            currentLevel = nextLevel;
        }

        return currentLevel['T'][3, 1];

        static long[,] GetNextCosts(Room room, Dictionary<char, long[,]> lowerLevelDistances)
        {
            var n = room.Rec.Size;
            var totalNodes = n * n * 4;
            var graph = new List<(int, long)>[totalNodes];
            for (var i = 0; i < totalNodes; i++)
                graph[i] = [];

            int Node(int r, int c, int d) => ((r * n + c) * 4) + d;

            for (var r = 0; r < n; r++)
            for (var c = 0; c < n; c++)
            {
                var dist = lowerLevelDistances[room.Rec.Room[r, c]];
                for (var d1 = 0; d1 < 3; d1++)
                for (var d2 = d1 + 1; d2 < 4; d2++)
                    if (dist[d1, d2] != -1)
                    {
                        var n1 = Node(r, c, d1);
                        var n2 = Node(r, c, d2);
                        var d = dist[d1, d2];
                        graph[n1].Add((n2, d));
                        graph[n2].Add((n1, d));
                    }
            }

            for (var r = 0; r < n; r++)
            for (var c = 0; c < n; c++)
            {
                if (r < n - 1)
                {
                    var a = Node(r, c, 2);
                    var b = Node(r + 1, c, 0);
                    graph[a].Add((b, 1));
                    graph[b].Add((a, 1));
                }

                if (c < n - 1)
                {
                    var a = Node(r, c, 1);
                    var b = Node(r, c + 1, 3);
                    graph[a].Add((b, 1));
                    graph[b].Add((a, 1));
                }
            }

            // In fact, our input ensures that all non-center doors in the room after each recursion
            // are dead ends, which means that each side of the room after each recursion still has
            // only one valid door. (i.e. the center door)
            // I am very **dissatisfied** with this default rule, it has stuck me for a long time.

            var maxN = n - 1;
            var midN = maxN / 2;
            int[] outerDoors =
            [
                Node(0, midN, 0),
                Node(midN, maxN, 1),
                Node(maxN, midN, 2),
                Node(midN, 0, 3),
            ];

            var result = new long[4, 4];
            for (var i = 0; i < 3; i++)
            {
                var dist = Dijkstra(outerDoors[i]);
                for (var j = i + 1; j < 4; j++)
                    result[j, i] = result[i, j] = dist[outerDoors[j]];
            }
            return result;

            long[] Dijkstra(int source)
            {
                var dist = new long[totalNodes];
                Array.Fill(dist, -1);

                var q = new PriorityQueue<int, long>();

                dist[source] = 0;
                q.Enqueue(source, 0);

                while (q.TryDequeue(out var u, out var d))
                    foreach (var (v, w) in graph[u])
                    {
                        long nd = d + w;
                        if (dist[v] == -1 || nd < dist[v])
                            q.Enqueue(v, dist[v] = nd);
                    }

                return dist;
            }
        }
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
