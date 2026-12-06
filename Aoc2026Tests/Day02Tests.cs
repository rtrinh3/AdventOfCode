using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/2
// --- Day 2: Fulminating Farmland ---
[TestClass()]
public class Day02Tests
{
    [TestMethod()]
    public void Day02_Part1_Example1_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example1.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("16", answer);
    }
    
    [TestMethod()]
    public void Day02_Part1_Example2_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example2.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("11", answer);
    }
    
    [TestMethod()]
    public void Day02_Part1_Example3_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example3.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("30", answer);
    }
    
    [TestMethod()]
    public void Day02_Part1_Example4_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example4.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("35", answer);
    }

    [TestMethod()]
    public void Day02_Part1_Input_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-input.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("3341", answer);
    }

    [TestMethod()]
    public void Day02_Part2_Example5_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example5.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("32", answer);
    }

    [TestMethod()]
    public void Day02_Part2_Example6_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example6.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("33", answer);
    }

    [TestMethod()]
    public void Day02_Part2_Example7_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example7.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("55", answer);
    }

    [TestMethod()]
    public void Day02_Part2_Example8_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-example8.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("103", answer);
    }

    [TestMethod()]
    public void Day02_Part2_Input_Test()
    {
        var instance = new Day02(File.ReadAllText("inputs/day02-input.txt"));
        var answer = instance.Part2();
        Assert.AreEqual("5497", answer);
    }
}
