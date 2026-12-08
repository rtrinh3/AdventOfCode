using System.Text.RegularExpressions;

namespace Aoc2026;

// https://adventofcode.com/2026/day/8
// --- Day 8: Word Pass ---
public class Day08 : AocCommon.IAocDay
{
    private readonly string _seed;
    private readonly int _start;
    private readonly int _length;

    public Day08(string input)
    {
        var parse = Regex.Match(input, @"Seed: (\w+)\s+Password start: (\d+)\s+Password length: (\d+)");
        _seed = parse.Groups[1].Value;
        _start = int.Parse(parse.Groups[2].ValueSpan);
        _length = int.Parse(parse.Groups[3].ValueSpan);
    }

    public string Part1()
    {
        List<char> letters = new(_seed);
        int iteration = 0;
        while (letters.Count < _start + _length)
        {
            iteration++;
            for (int i = 0; i < iteration; i++)
            {
                letters.Add(letters[iteration * 2 - 2 - i]);
            }
        }
        string answer = string.Join("", letters.Skip(_start - 1).Take(_length));
        return answer;
    }

    public string Part2()
    {
        throw new NotImplementedException();
    }
}
