using AdventOfCode2026;
using Common.AdventOfCode;

namespace Tests;

public class AOC26_DayTests
{
    [SetUp]
    public void Setup()
    {
    }
    
    [TestCaseSource(nameof(DayTestData))]
    public void DayTest(Day day, long expectedResultTask1, long expectedResultTask2)
    {
        var testDataPath = Path.Combine(Environment.CurrentDirectory, @"TestData2026", $"{day.GetType().Name}.txt");
        var testData = File.ReadAllLines(testDataPath);
        Assert.Multiple(() =>
        {
            Assert.That(day.RunTask1(testData), Is.EqualTo(expectedResultTask1));
            Assert.That(day.RunTask2(testData), Is.EqualTo(expectedResultTask2));
        });
    }
    
    private static object[] DayTestData =
    {
        new object[] { new Day1(), 186276, 193050 }
    };
}