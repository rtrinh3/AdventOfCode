using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/6
// --- Day 6: Obscured Airfield ---
[TestClass()]
public class Day06Tests
{
    [TestMethod()]
    public void Day06_Part1_Example_Test()
    {
        var instance = new Day06(File.ReadAllText("inputs/day06-example.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("6", answer);
    }

    [TestMethod()]
    public void Day06_Part1_Input_Test()
    {
        var instance = new Day06(File.ReadAllText("inputs/day06-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("854", answer);
    }

    [TestMethod()]
    public void Day06_Part2_Input_Test()
    {
        var instance = new Day06(File.ReadAllText("inputs/day06-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("45,57", answer);
    }
}
