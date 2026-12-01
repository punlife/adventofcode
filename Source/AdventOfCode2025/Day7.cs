using Common.AdventOfCode;

namespace AdventOfCode2025;

public class Day7 : Day
{
    public long RunTask1(string[] input)
    {
        var tachyon = new TachyonSchematic(input);
        tachyon.ProcessBeam(tachyon.StartingBeam);
        return tachyon.SplittersHit.Count;
    }

    public long RunTask2(string[] input)
    {
        var beamSplitCount = 0;

        throw new NotImplementedException();
    }
}

public class TachyonSchematic
{
    public HashSet<TachyonCoordinates> SplittersHit { get; }
    public Beam StartingBeam { get; }
    private Queue<Beam> RemainingBeams { get; }
    private int xLength { get; }
    private int yLength { get; }
    private char[,] Map { get; }

    public TachyonSchematic(string[] input)
    {
        SplittersHit = [];
        xLength = input[0].Length;
        yLength = input.Length;
        Map = CreateMap(input);
        StartingBeam = new Beam() { StartCoordinates = new TachyonCoordinates { X = input[0].IndexOf('S'), Y = 0 } };
        RemainingBeams = new Queue<Beam>();
        RemainingBeams.Enqueue(StartingBeam);
    }

    private char[,] CreateMap(string[] input)
    {
        var newMap = new char[yLength, xLength];
        for (var i = 0; i < yLength; i++)
        {
            var line = input[i];
            for (var j = 0; j < xLength; j++)
            {
                newMap[i, j] = line[j];
            }
        }

        return newMap;
    }

    public void ProcessBeam(Beam beam)
    {
        var x = beam.StartCoordinates.X;
        var y = beam.StartCoordinates.Y;
        var currentBeam = beam;
        
        void UpdateCurrentBeamToNextBeam()
        {
            currentBeam = RemainingBeams.Dequeue(); 
            x = currentBeam.StartCoordinates.X;
            y = currentBeam.StartCoordinates.Y;
        }
        
        while (RemainingBeams.Count > 0)
        {
            var currentCoordinates = new TachyonCoordinates { X = x, Y = y };
            var value = Map[y, x];
            
            if (value.Equals('^'))
            {
                SplittersHit.Add(currentCoordinates);
                
                currentBeam.EndCoordinates = currentCoordinates;
                RemainingBeams.Enqueue(new Beam { StartCoordinates = new TachyonCoordinates { X = x - 1, Y = y + 1 } });
                RemainingBeams.Enqueue(new Beam { StartCoordinates = new TachyonCoordinates { X = x + 1, Y = y + 1 } });
                UpdateCurrentBeamToNextBeam();
            }
            else
            {
                Map[y, x] = '|';
            }
            
            if (y == yLength - 1)
            {
                currentBeam.EndCoordinates = currentCoordinates;
                UpdateCurrentBeamToNextBeam();
                continue;
            }
            y++;
        }
    }
}

public record struct TachyonCoordinates()
{
    public int X { get; init; }
    public int Y { get; init; }
}

public class Beam()
{
    public TachyonCoordinates StartCoordinates { get; init; }
    public TachyonCoordinates EndCoordinates { get; set; }
}