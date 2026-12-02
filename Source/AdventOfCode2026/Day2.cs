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
        var sequence = input[0];
        var characterFrequency = GetFrequencySequence(input[0]);
    
        var waypoints = "roygbv";
        var waypointsLength = waypoints.Length;
        var waypointIndexes = GetIndexLookupDictionary(waypoints);
        var totalDistance = 0;
        var lastCharacter = 'r';
        
        
        for (var index = 0; index < sequence.Length; index++)
        {
            var pair = waypoints
                .Where(Character => characterFrequency.ContainsKey(Character) && characterFrequency[Character] > 0)
                .Select(Character => new { Character, Distance = GetCurrentDistanceTravelled(waypointIndexes[lastCharacter], waypointIndexes[Character], waypointsLength) })
                .MaxBy(p => p.Distance);
            
            totalDistance += pair.Distance;
            lastCharacter = pair.Character;
            characterFrequency[lastCharacter] -= 1;
        }

        return totalDistance;
    }

    static int GetCurrentDistanceTravelled(int lastIndex, int indexOfWaypoint, int waypointsLength)
    {
        /*
         * index = 0, destination = 4, destination - index = distance travelled
         * index = 5, destination = 5, waypointLength (roundtrip) = distance travelled
         * index = 3, destination = 1, waypointLength + destination - index =
         */
            var distanceTravelled = 0;
            if (lastIndex == indexOfWaypoint)
                return waypointsLength;
            if (lastIndex < indexOfWaypoint)
                return indexOfWaypoint - lastIndex;
            return waypointsLength + indexOfWaypoint - lastIndex;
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