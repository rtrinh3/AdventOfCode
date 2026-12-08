using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/7
// --- Day 7: Lava Flows ---
[TestClass()]
public class Day07Tests
{
    [TestMethod()]
    public void Day07_Part1_Example_Test()
    {
        var instance = new Day07(File.ReadAllText("inputs/day07-example.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("10185,13797", answer);
    }

    [TestMethod()]
    public void Day07_Part1_Input_Test()
    {
        var instance = new Day07(File.ReadAllText("inputs/day07-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("15589,12211", answer);
    }

    [TestMethod()]
    public void Day07_Part2_Input_Test()
    {
        var instance = new Day07(File.ReadAllText("inputs/day07-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("???", answer);
    }
}
