namespace Aoc2026;

// https://adventofcode.com/2026/day/1
// --- Day 1: Dusty Shed ---
public class Day01 : AocCommon.IAocDay
{
    private record IdCount(int Id, int Count);
    private readonly IdCount[] idCounts;

    public Day01(string input)
    {
        var ids = AocCommon.Parsing.IntsPositive(input);
        idCounts = ids.GroupBy(x => x).Select(g => new IdCount(g.Key, g.Count())).OrderBy(x => x.Count).ToArray();
    }

    public string Part1()
    {        
        var answer = idCounts.TakeLast(3).Aggregate(1, (acc, item) => acc * item.Id);
        return answer.ToString();
    }

    public string Part2()
    {
        var answer = idCounts.Take(3).Aggregate(1, (acc, item) => acc * item.Id);
        return answer.ToString();
    }
}
