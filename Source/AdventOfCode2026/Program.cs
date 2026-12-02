// See https://aka.ms/new-console-template for more information

using AdventOfCode2026;
using Common.AdventOfCode;

class Program
{
    static void Main(string[] args)
    {
        var days = GetDayList();
        Console.WriteLine("[-----------------------------------------------Advent of Code:2026-----------------------------------------------]");
        foreach (var day in days)
        {
            var inputData = GetTestDataPath(day.GetType().Name);
            Console.WriteLine($"------------------------------- {day.GetType().Name} -------------------------------");

            AocRunner.RunTask(() => day.RunTask1(inputData), true);
            AocRunner.RunPerformanceTests(() => day.RunTask1(inputData));
            AocRunner.RunTask(() => day.RunTask2(inputData), false);
            AocRunner.RunPerformanceTests(() => day.RunTask2(inputData));
        }
    }

    static List<Day> GetDayList() => [new Day1(), new Day2()];

    static string[] GetTestDataPath(string name)
    {
        var path = Path.Combine(Environment.CurrentDirectory, @"Data2026", $"{name}.txt");
        return File.ReadAllLines(path);
    }
}