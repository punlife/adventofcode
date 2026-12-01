using System.Globalization;
using Common.AdventOfCode;
using CsvHelper;

namespace AdventOfCode2025;

public class Day9 : Day
{
    public long RunTask1(string[] input)
    {
        var rectangleConstructor = new RectangleConstructor(input);
        return rectangleConstructor.FindLargestRectangle();
    }

    public long RunTask2(string[] input)
    {
        throw new NotImplementedException();
    }
}

public class RectangleConstructor
{
    public PointCoordinates[] points { get; init; }

    public RectangleConstructor(string[] input)
    {
        points = LoadData(input);
    }

    public long FindLargestRectangle()
    {
        var currentLargestRectangle = 0l;

        for (var i = 0; i < points.Length; i++)
        {
            for (var j = 1; j < points.Length; j++)
            {
                var firstCorner = points[i];
                var secondCorner = points[j];
                var size = GetRectangleSize(firstCorner, secondCorner);

                if (currentLargestRectangle < size)
                    currentLargestRectangle = size;
            }
        }

        return currentLargestRectangle;
    }

    private long GetRectangleSize(PointCoordinates start, PointCoordinates end)
    {
        var xSize = Math.Abs(end.X - start.X) + 1;
        var ySize = Math.Abs(end.Y - start.Y) + 1;
        return xSize * ySize;
    }

    private PointCoordinates[] LoadData(string[] input)
    {
        return input
            .Select(s =>
            {
                var split = s.Split(',');
                return new PointCoordinates
                {
                    X = long.Parse(split[0]),
                    Y = long.Parse(split[1])
                };
            })
            .ToArray();
    }
}

public record PointCoordinates
{
    public long X { get; init; }
    public long Y { get; init; }
}