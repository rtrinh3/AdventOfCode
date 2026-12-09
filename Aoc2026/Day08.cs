using System.Text;
using System.Text.RegularExpressions;

namespace Aoc2026;

// https://adventofcode.com/2026/day/8
// --- Day 8: Word Pass ---
public class Day08 : AocCommon.IAocDay
{
    private readonly string _seed;
    private readonly int _originalStart;
    private readonly int _length;
    private readonly List<long> _iterationLengths; // _iterationLengths[i] gives the length of the string at the i_th iteration; _iterationLengths[0], before any iterations, is the length of the seed.

    public Day08(string input)
    {
        var parse = Regex.Match(input, @"Seed: (\w+)\s+Password start: (\d+)\s+Password length: (\d+)");
        _seed = parse.Groups[1].Value;
        _originalStart = int.Parse(parse.Groups[2].ValueSpan);
        _length = int.Parse(parse.Groups[3].ValueSpan);
        _iterationLengths = [_seed.Length];
    }

    public string Part1()
    {
        var answer = DoPuzzle(_originalStart);
        return answer;
    }

    public string Part2()
    {
        var answer = DoPuzzle(100000000000000L + _originalStart);
        return answer;
    }

    private string DoPuzzle(long start)
    {
        StringBuilder answer = new();
        for (int i = 0; i < _length; i++)
        {
            var originalIndex = GetOriginalIndex(start + i);
            char seedChar = _seed[(int)originalIndex - 1];
            answer.Append(seedChar);
        }
        return answer.ToString();
    }

    private long GetOriginalIndex(long index)
    {
        while (_iterationLengths[^1] < index)
        {
            _iterationLengths.Add(_iterationLengths[^1] + _iterationLengths.Count);
        }
        while (index > _seed.Length)
        {
            var iteration = _iterationLengths.BinarySearch(index);
            if (iteration < 0)
            {
                iteration = ~iteration;
            }
            var iterationLength = _iterationLengths[iteration];
            var distance = iterationLength - index;
            var source = iteration + distance;
            index = source;
        }
        return index;
    }
}
