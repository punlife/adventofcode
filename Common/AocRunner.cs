using System.Diagnostics;

namespace Common.AdventOfCode;

public class AocRunner
{
    
    public static void RunTask(Func<long> taskToRun, bool task1)
    {
        var result = taskToRun.Invoke();
        var stringTask = task1 ? "Task 1" : "Task 2";
        Console.WriteLine("{0} | Result: {1}", stringTask, result);
    }
    
    public static void RunPerformanceTests(Action taskToRun)
    {
        var performanceStatistics = RunPerformanceTestForTask(taskToRun);

        Console.WriteLine("Average Execution over {0} runs: {1:0.0000}ms\t | Fastest Execution: {2:0.0000}ms\t | Slowest Execution: {3:0.0000}ms\t ",
            performanceStatistics.RunCount, performanceStatistics.AverageTime, performanceStatistics.MinTime, performanceStatistics.MaxTime);
        
    }
    
    public static PerformanceStatistics RunPerformanceTestForTask(Action taskToRun)
    {
        var runCount = 100;
        var times = new List<double>();
        var maxTime = 0d;
        var minTime = double.MaxValue;
        for (var i = 0; i < runCount; i++)
        {
            var stopwatchTask = Stopwatch.StartNew();
            taskToRun.Invoke();
            stopwatchTask.Stop();

            var currentTime = stopwatchTask.Elapsed.TotalMilliseconds;
            times.Add(currentTime);
            if (maxTime < currentTime)
                maxTime = currentTime;
            if (minTime > currentTime)
                minTime = currentTime;
        }

        return new PerformanceStatistics()
        {
            MaxTime = maxTime,
            MinTime = minTime,
            AverageTime = times.Sum(t => t) / times.Count,
            RunCount = runCount
        };
    }
}