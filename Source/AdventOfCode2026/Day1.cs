using Common.AdventOfCode;

namespace AdventOfCode2026;

public class Day1 : Day
{
    
   
    public long RunTask1(string[] input)
    {
        var frequencyDict = CreateAndPopulateFrequencyDict(input);
        var multipliedValue = frequencyDict
            .OrderByDescending(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1l, (x,y) => x * y);
        
        return multipliedValue;
    }

    public long RunTask2(string[] input)
    {
        var frequencyDict = CreateAndPopulateFrequencyDict(input);
        var multipliedValue = frequencyDict
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .Select(kvp => kvp.Key)
            .Aggregate(1l, (x,y) => x * y);
        
        return multipliedValue;
    }
    
    private Dictionary<long, long> CreateAndPopulateFrequencyDict(string[] input)
    {
        var frequencyDict = new Dictionary<long, long>();
        foreach (var line in input)
        {
            var number = long.Parse(line);
            if (!frequencyDict.TryAdd(number, 1))
                frequencyDict[number] += 1;
        }
        return frequencyDict;
    }
}