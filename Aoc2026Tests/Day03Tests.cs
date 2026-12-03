using Aoc2026;

namespace Aoc2026Tests;

// https://adventofcode.com/2026/day/3
// --- Day 3: Foggy Forest ---
[TestClass()]
public class Day03Tests
{
    [TestMethod()]
    public void Day03_Part1_Example01_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example01.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("1", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example02_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example02.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("1", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example03_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example03.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("1", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example04_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example04.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("1", answer);
    }
    [TestMethod()]
    public void Day03_Part1_Example05_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example05.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("2", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example06_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example06.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("2", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example07_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example07.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("2", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example08_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example08.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("2", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example09_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example09.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("5", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Example10_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-example10.txt"));
        var answer = instance.Part1();
        Assert.AreEqual("30", answer);
    }

    [TestMethod()]
    public void Day03_Part1_Input_Test()
    {
        var instance = new Day03(File.ReadAllText("inputs/day03-input.txt"));
        var answer = instance.Part1();
        // Assert.AreEqual("112105312", answer);
        Assert.Inconclusive(answer);
    }

    // [TestMethod()]
    // public void Day03_Part2_Example_Test()
    // {
    //     var instance = new Day03(File.ReadAllText("inputs/day03-example.txt"));
    //     var answer = instance.Part2();
    //     Assert.Inconclusive(answer);
    // }

    // [TestMethod()]
    // public void Day03_Part2_Input_Test()
    // {
    //     var instance = new Day03(File.ReadAllText("inputs/day03-input.txt"));
    //     var answer = instance.Part2();
    //     Assert.Inconclusive(answer);
    // }
}
