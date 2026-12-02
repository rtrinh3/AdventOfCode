namespace Aoc2026;

// https://adventofcode.com/2026/day/1
// --- Day 1: Dusty Shed ---
public class Day01(string input) : AocCommon.IAocDay
{
    public string Part1()
    {
        var ids = AocCommon.Parsing.IntsPositive(input);
        var counts = ids.GroupBy(x => x).Select(g => (g.Key, g.Count())).OrderBy(x => x.Item2).ToArray();
        var answer = counts.TakeLast(3).Aggregate(1, (acc, item) => acc * item.Key);
        return answer.ToString();
    }

    public string Part2()
    {
        var ids = AocCommon.Parsing.IntsPositive(input);
        var counts = ids.GroupBy(x => x).Select(g => (g.Key, g.Count())).OrderBy(x => x.Item2).ToArray();
        var answer = counts.Take(3).Aggregate(1, (acc, item) => acc * item.Key);
        return answer.ToString();
    }
}
