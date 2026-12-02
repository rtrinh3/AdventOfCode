using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/1
// --- Day 1: Dusty Shed ---
[TestClass()]
public class Day01Tests
{
    [TestMethod()]
    public void Day01_Part1_Example_Test()
    {
        var instance = new Day01(File.ReadAllText("inputs/day01-example.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("186276", answer);
    }

    [TestMethod()]
    public void Day01_Part1_Input_Test()
    {
        var instance = new Day01(File.ReadAllText("inputs/day01-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("112105312", answer);
    }

    [TestMethod()]
    public void Day01_Part2_Example_Test()
    {
        var instance = new Day01(File.ReadAllText("inputs/day01-example.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("193050", answer);
    }

    [TestMethod()]
    public void Day01_Part2_Input_Test()
    {
        var instance = new Day01(File.ReadAllText("inputs/day01-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("142554384", answer);
    }
}
