using AocCommon;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Aoc2026;

// https://adventofcode.com/2026/day/5
// --- Day 5: Rhythmic Factory ---
public class Day05 : IAocDay
{
    private readonly List<Func<int, int>> buttons;

    public Day05(string input)
    {
        // Parse
        this.buttons = [];
        var digitsMatches = Regex.Matches(input, @"\[(\d+)\]");
        foreach (Match match in digitsMatches)
        {
            var value = match.Groups[1].ValueSpan;
            Debug.Assert(value.Length == 1);
            int numericValue = int.Parse(value);
            buttons.Add(x => x * 10 + numericValue);
        }
        var multiplyMatches = Regex.Matches(input, @"\[\*(\d+)\]");
        foreach (Match match in multiplyMatches)
        {
            var value = match.Groups[1].ValueSpan;
            int numericValue = int.Parse(value);
            buttons.Add(x => x * numericValue);
        }
        var divideMatches = Regex.Matches(input, @"\[/(\d+)\]");
        foreach (Match match in divideMatches)
        {
            var value = match.Groups[1].ValueSpan;
            int numericValue = int.Parse(value);
            buttons.Add(x => x / numericValue);
        }
        var replaceMatches = Regex.Matches(input, @"\[(\d+)->(\d+)\]");
        foreach (Match match in replaceMatches)
        {
            var oldValue = match.Groups[1].Value;
            Debug.Assert(oldValue.Length == 1);
            var newValue = match.Groups[2].Value;
            Debug.Assert(newValue.Length == 1);
            buttons.Add(x => int.Parse(x.ToString().Replace(oldValue, newValue)));
        }
        if (input.Contains("[oct]"))
        {
            buttons.Add(x => Convert.ToInt32(Convert.ToString(x, 8), 10));
        }
        if (input.Contains("[bksp]"))
        {
            buttons.Add(x => x / 10);
        }
    }

    public string Part1()
    {
        HashSet<int> allValues = [];
        HashSet<int> currentValues = [0];
        for (int i = 0; i < 3; i++)
        {
            HashSet<int> nextValues = [];
            foreach (var value in currentValues)
            {
                foreach (var button in buttons)
                {
                    nextValues.Add(button(value));
                }
            }
            nextValues.ExceptWith(allValues);
            currentValues = nextValues;
            allValues.UnionWith(nextValues);            
        }
        int answer = allValues.Sum();
        return answer.ToString();
    }

    public string Part2()
    {
        HashSet<int> allValues = [];
        HashSet<int> currentValues = [0];
        while (currentValues.Count > 0)
        {
            HashSet<int> nextValues = [];
            foreach (var value in currentValues)
            {
                foreach (var button in buttons)
                {
                    var newValue = button(value);
                    if (newValue < 10000)
                    {
                        nextValues.Add(newValue);
                    }
                }
            }
            nextValues.ExceptWith(allValues);
            currentValues = nextValues;
            allValues.UnionWith(nextValues);
        }
        int answer = allValues.Sum();
        return answer.ToString();
    }
}
