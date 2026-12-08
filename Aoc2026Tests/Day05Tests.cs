using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/5
// --- Day 5: Rhythmic Factory ---
[TestClass()]
public class Day05Tests
{
    [TestMethod()]
    public void Day05_Part1_Example_Test()
    {
        var instance = new Day05(File.ReadAllText("inputs/day05-example.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("4268", answer);
    }

    [TestMethod()]
    public void Day05_Part1_Input_Test()
    {
        var instance = new Day05(File.ReadAllText("inputs/day05-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("18787", answer);
    }

    [TestMethod()]
    public void Day05_Part2_Example_Test()
    {
        var instance = new Day05(File.ReadAllText("inputs/day05-example.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("35332647", answer);
    }

    [TestMethod()]
    public void Day05_Part2_Input_Test()
    {
        var instance = new Day05(File.ReadAllText("inputs/day05-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("41068008", answer);
    }
}
