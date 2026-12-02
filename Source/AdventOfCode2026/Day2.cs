using System.Text;
using Common.AdventOfCode;

namespace AdventOfCode2026;

public class Day2 : Day
{
    public long RunTask1(string[] input)
    {
        var sequence = input[0];
        var sequenceIndex = 0;

        var waypoints = "roygbv";
        var waypointsLength = waypoints.Length;
        var totalDistance = 0;
        var lastIndex = 0;
        foreach (var character in sequence)
        {
            var indexOfWaypoint = waypoints.IndexOf(character);
            totalDistance += GetCurrentDistanceTravelled(lastIndex, indexOfWaypoint, waypointsLength);
            lastIndex = indexOfWaypoint;
        }

        return totalDistance;
    }

    public long RunTask2(string[] input)
    {
        var characterFrequency = GetFrequencySequence(input[0]);
    
        var waypoints = "roygbv";
        var waypointsLength = waypoints.Length;
        var waypointIndexes = GetIndexLookupDictionary(waypoints);
        var totalDistance = 0l;
        
        var lastColourIndex = 0;
        var nextColourIndex = 0;
        var remainingColours = characterFrequency.Count;
        while (remainingColours > 0 )
        {
            if (characterFrequency.ContainsKey(waypoints[nextColourIndex]) && characterFrequency[waypoints[nextColourIndex]] > 0)
            {
                var colour = waypoints[nextColourIndex];
                var amountLeft = characterFrequency[colour];
                var distance = GetCurrentDistanceTravelled(lastColourIndex, nextColourIndex, waypointsLength);
                var distanceForColour = distance + waypointsLength * (amountLeft - 1);
                
                characterFrequency[colour] = 0;
                lastColourIndex = waypointIndexes[colour];
                remainingColours--;
                
                totalDistance += distanceForColour;
            }
            else
            {
                nextColourIndex = lastColourIndex == 0 
                    ? waypointsLength - 1 
                    : nextColourIndex - 1;
            }
        }

        return totalDistance;
    }

    static int GetCurrentDistanceTravelled(int current, int destination, int waypointsLength)
    {
        /*
         * index = 0, destination = 4, ((4 - 0 + 5 = 9) % 6 = 3) + 1 = 4
         * index = 5, destination = 5, ((5 - 5 + 5 = 5) % 6 = 5) + 1 = 6
         * index = 3, destination = 1, ((1 - 3 + 5 = 3) % 6 = 3) + 1 = 4
         */
        return (destination - current + (waypointsLength-1)) % waypointsLength + 1;
    }
    
    static Dictionary<char, int> GetIndexLookupDictionary(string waypoints)
    {
        var frequencyDict = new Dictionary<char, int>();
        for (var index = 0; index < waypoints.Length; index++)
        {
            frequencyDict.Add(waypoints[index], index);
        }
        return frequencyDict;
    }
    
    static Dictionary<char, int> GetFrequencySequence(string sequence)
    {
        var frequencyDict = new Dictionary<char, int>();
        foreach (var character in sequence)
        {
            if (!frequencyDict.TryAdd(character, 1))
                frequencyDict[character] += 1;
        }
        
        return frequencyDict;
    }
}