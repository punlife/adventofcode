using System.Diagnostics;
using System.Text.RegularExpressions;
using Common.AdventOfCode;

namespace AdventOfCode2025;

class Program
{
    static void Main(string[] args)
    {
        var days = GetDayList();
        Console.WriteLine("[-----------------------------------------------Advent of Code:2025-----------------------------------------------]");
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
    
    static List<Day> GetDayList() => [new Day1(), new Day2(), new Day3(), new Day4(), new Day5(), new Day6(), new Day9()];
    
    static string[] GetTestDataPath(string name)
    {
        var path = Path.Combine(Environment.CurrentDirectory, @"Data2025", $"{name}.txt");
        return File.ReadAllLines(path);
    }
    
}