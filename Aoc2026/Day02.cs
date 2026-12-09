namespace Aoc2026;

// https://adventofcode.com/2026/day/2
// --- Day 2: Fulminating Farmland ---
public class Day02(string input) : AocCommon.IAocDay
{
    public string Part1()
    {
        var answer = ExecuteProgram(input.Trim());
        return answer.ToString();
    }

    public string Part2()
    {
        const string COLOR_PRIORITY = "rvbgyo";
        string rearrangedProgram = string.Join("", input.Trim().OrderBy(c => COLOR_PRIORITY.IndexOf(c)));
        var answer = ExecuteProgram(rearrangedProgram);
        return answer.ToString();
    }

    private int ExecuteProgram(string program)
    {
        const string PATTERN = "roygbv";
        int position = 0;
        foreach (var instruction in program)
        {
            int nextIndex = PATTERN.IndexOf(instruction);
            int currentIndex = position % PATTERN.Length;
            int cycleStart = position - currentIndex;
            if (currentIndex >= nextIndex)
            {
                cycleStart += PATTERN.Length;
            }
            position = cycleStart + nextIndex;
        }
        return position;
    }
}
