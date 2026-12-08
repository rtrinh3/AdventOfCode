using AocCommon;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Aoc2026;

// https://adventofcode.com/2026/day/7
// --- Day 7: Lava Flows ---
public class Day07 : AocCommon.IAocDay
{
    private readonly Dictionary<string, Lazy<VectorXY>> variables;

    public Day07(string input)
    {
        this.variables = new();
        foreach (string line in Parsing.SplitLines(input))
        {
            var matchIsAt = Regex.Match(line, @"^([A-Z]*) is at (.*),(.*)$");
            var matchIsFrom = Regex.Match(line, @"^([A-Z]*) is (.*),(.*) from ([A-Z]*)$");
            var matchIsBetween = Regex.Match(line, @"^([A-Z]*) is between ([A-Z]*) and ([A-Z]*)$");
            if (matchIsAt.Success)
            {
                string name = matchIsAt.Groups[1].Value;
                VectorXY value = new(int.Parse(matchIsAt.Groups[2].ValueSpan), int.Parse(matchIsAt.Groups[3].ValueSpan));
                variables[name] = new Lazy<VectorXY>(value);
            }
            else if (matchIsFrom.Success)
            {
                string name = matchIsFrom.Groups[1].Value;
                VectorXY offset = new(int.Parse(matchIsFrom.Groups[2].ValueSpan), int.Parse(matchIsFrom.Groups[3].ValueSpan));
                string from = matchIsFrom.Groups[4].Value;
                variables[name] = new Lazy<VectorXY>(() => variables[from].Value + offset);
            }
            else if (matchIsBetween.Success)
            {
                string name = matchIsBetween.Groups[1].Value;
                string x = matchIsBetween.Groups[2].Value;
                string y = matchIsBetween.Groups[3].Value;
                variables[name] = new Lazy<VectorXY>(() =>
                {
                    var sum = variables[x].Value + variables[y].Value;
                    Debug.Assert(sum.X % 2 == 0 && sum.Y % 2 == 0);
                    VectorXY result = new(sum.X / 2, sum.Y / 2);
                    return result;
                });
            }
            else
            {
                throw new Exception("No match: " + line);
            }
        }
    }

    public string Part1()
    {
        var answer = variables["SHOVEL"].Value;
        return $"{answer.X},{answer.Y}";
    }

    public string Part2()
    {
        var answer = variables["X"].Value;
        return $"{answer.X},{answer.Y}";
    }
}
