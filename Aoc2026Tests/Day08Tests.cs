using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/6
// --- Day 6: Obscured Airfield ---
[TestClass()]
public class Day08Tests
{
    [TestMethod()]
    public void Day08_Part1_Example_Test()
    {
        var instance = new Day08(File.ReadAllText("inputs/day08-example.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("dceacbed", answer);
    }

    [TestMethod()]
    public void Day08_Part1_Input_Test()
    {
        var instance = new Day08(File.ReadAllText("inputs/day08-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("hgtdcwscvstdcvhg", answer);
    }

    [TestMethod()]
    public void Day08_Part2_Example_Test()
    {
        var instance = new Day08(File.ReadAllText("inputs/day08-example.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("edebcaac", answer);
    }

    [TestMethod()]
    public void Day08_Part2_Input_Test()
    {
        var instance = new Day08(File.ReadAllText("inputs/day08-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("tsvcwshgcdcwshgt", answer);
    }
}
