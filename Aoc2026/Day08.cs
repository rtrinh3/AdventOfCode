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

    public Day08(string input)
    {
        var parse = Regex.Match(input, @"Seed: (\w+)\s+Password start: (\d+)\s+Password length: (\d+)");
        _seed = parse.Groups[1].Value;
        _originalStart = int.Parse(parse.Groups[2].ValueSpan);
        _length = int.Parse(parse.Groups[3].ValueSpan);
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
            var sourceIndex = GetSourceIndex(start + i);
            char seedChar = _seed[sourceIndex - 1];
            answer.Append(seedChar);
        }
        return answer.ToString();
    }

    private int GetSourceIndex(long index)
    {
        while (index > _seed.Length)
        {
            // index = _seed.Length + iteration*(iteration+1)/2 => iteration**2 + iteration - 2*(index-_seed.Length) = 0, solve for iteration
            var c = -2 * (index - _seed.Length);
            var root = (-1 + Math.Sqrt(1 - 4 * c)) / 2; // Quadratic formula
            var iteration = (long)Math.Ceiling(root);
            var iterationLength = _seed.Length + iteration * (iteration + 1) / 2;
            var distance = iterationLength - index;
            var source = iteration + distance;
            index = source;
        }
        return (int)index;
    }
}
