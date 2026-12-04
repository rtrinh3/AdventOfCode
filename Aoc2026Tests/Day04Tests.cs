using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/4
// --- Day 4: Perilous Pier ---
[TestClass()]
public class Day04Tests
{
    [TestMethod()]
    public void Day04_Part1_Example1_Test()
    {
        var instance = new Day04(File.ReadAllText("inputs/day04-example1.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("16", answer);
    }

    [TestMethod()]
    public void Day04_Part1_Input_Test()
    {
        var instance = new Day04(File.ReadAllText("inputs/day04-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("7928", answer);
    }

    [TestMethod()]
    public void Day04_Part2_Example2_Test()
    {
        var instance = new Day04(File.ReadAllText("inputs/day04-example2.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("16", answer);
    }

    [TestMethod()]
    public void Day04_Part2_Input_Test()
    {
        var instance = new Day04(File.ReadAllText("inputs/day04-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("1844", answer);
    }
}
