using System.Text.RegularExpressions;
using Common.AdventOfCode;

namespace AdventOfCode2025;

public class Day10 : Day
{
    public long RunTask1(string[] input)
    {
        var machines = LoadMachines(input);

        return -1;
    }

    public long RunTask2(string[] input)
    {
        throw new NotImplementedException();
    }

    private List<FactoryMachine> LoadMachines(string[] input)
    {
        var lightsRegex = @"\[(.*)\]";
        var buttonRegex = @"\(([0-9],*[0-9]*)\)";
        var joltageRegex = @"\{(.*)}";
        
        var factoryMachines = new List<FactoryMachine>();
        foreach (var line in input)
        {
            var targetLights = Regex.Match(line, lightsRegex).Groups[1].Value
                .Select((character, index) => new { index, character })
                .Where(v => v.character == '#')
                .Select(v => v.index)
                .ToHashSet();
            var buttons = Regex.Matches(line, buttonRegex)
                .Select(s => s.Value.Replace("(", "").Replace(")", "").Split(',').Select(int.Parse).ToList())
                .Select(s => new FactoryMachineButton() { LightIndexes = s })
                .ToList();
            var joltage = Regex.Match(line, joltageRegex).Groups[1].Value
                .Split(",")
                .Select(int.Parse)
                .ToList();
            factoryMachines.Add(new FactoryMachine()
            {
                TargetLights = targetLights,
                Buttons = buttons,
                Joltage = joltage
            });
        }

        return factoryMachines;
    }
}

public class FactoryMachine
{
    public HashSet<int> TargetLights { get; init; }
    public List<FactoryMachineButton> Buttons { get; init; }
    public List<int> Joltage { get; init; }
}

public class FactoryMachineButton
{
    public List<int> LightIndexes { get; init; }
}