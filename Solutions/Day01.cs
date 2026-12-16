using Aoc2026.Utils;

namespace Aoc2026.Solutions;

public class Day01 : Solution<int>
{
    private static List<KeyValuePair<int, int>> GetIdsArr(string input)
    {
        var idsDict = new Dictionary<int, int>();

        foreach (var i in input.Split('\n'))
        {
            var id = int.Parse(i);
            if (idsDict.TryGetValue(id, out _))
                idsDict[id]++;
            else
                idsDict.Add(id, 1);
        }

        var idsArr = new List<KeyValuePair<int, int>>();
        foreach (var kv in idsDict)
            idsArr.Add(kv);

        return idsArr;
    }

    private static int GetAnswer(List<KeyValuePair<int, int>> arr)
    {
        int ans = 1;
        for (int i = 0; i < 3; i++)
            ans *= arr[i].Key;
        return ans;
    }

    protected override int Part1(string input)
    {
        var idsArr = GetIdsArr(input);
        idsArr.Sort(static (kv1, kv2) => kv2.Value - kv1.Value);
        return GetAnswer(idsArr);
    }

    protected override int Part2(string input)
    {
        var idsArr = GetIdsArr(input);
        idsArr.Sort(static (kv1, kv2) => kv1.Value - kv2.Value);
        return GetAnswer(idsArr);
    }
}
