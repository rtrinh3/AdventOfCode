namespace Aoc2026;

// https://adventofcode.com/2026/day/4
// --- Day 4: Perilous Pier ---
public class Day04(string input) : AocCommon.IAocDay
{
    public string Part1()
    {        
        var lines = AocCommon.Parsing.SplitLines(input);
        int answer = 0;
        foreach (var line in lines)
        {
            var programLength = FindProgramLength(line);
            answer += programLength;
        }
        return answer.ToString();
    }

    static int FindProgramLength(string output)
    {
        for (int programLength = 1; programLength <= output.Length; programLength++)
        {
            bool foundLength = true;
            char[] program = new char[programLength];
            for (int i = 0; i < output.Length; i++)
            {
                if (output[i] == '?') continue;
                if (program[i % programLength] == '\0')
                {
                    program[i % programLength] = output[i];
                }
                else if (program[i % programLength] != output[i])
                {
                    foundLength = false;
                    break;
                }
            }
            if (foundLength)
            {
                return programLength;
            }
        }
        throw new Exception("No answer found!?");
    }

    public string Part2()
    {
        string concatenated = input.ReplaceLineEndings("");
        var answer = FindProgramLength(concatenated);
        return answer.ToString();
    }
}
