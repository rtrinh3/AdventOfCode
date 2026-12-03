using AocCommon;
using System.Diagnostics;

namespace Aoc2026;

// https://adventofcode.com/2026/day/3
// --- Day 3: Foggy Forest ---
public class Day03(string input) : IAocDay
{
    public string Part1()
    {
        var grid = new Grid(input, '.');
        HashSet<VectorRC> points = new();
        List<VectorRC>[] pointsPerRow = new List<VectorRC>[grid.Height];
        for (int row = 0; row < grid.Height; row++)
        {
            pointsPerRow[row] = new List<VectorRC>();
            for (int col = 0; col < grid.Width; col++)
            {
                if (grid.Get(row, col) == '#')
                {
                    points.Add(new(row, col));
                    pointsPerRow[row].Add(new(row, col));
                }
            }
        }

        int answer = 0;
        for (int row = 0; row < grid.Height; row++)
        {
            for (int i = 0; i < pointsPerRow[row].Count; i++)
            {
                for (int j = i + 1; j < pointsPerRow[row].Count; j++)
                {
                    int squareSide = pointsPerRow[row][j].Col - pointsPerRow[row][i].Col;
                    VectorRC bottomLeft = new(pointsPerRow[row][i].Row + squareSide, pointsPerRow[row][i].Col);
                    VectorRC bottomRight = new(pointsPerRow[row][i].Row + squareSide, pointsPerRow[row][i].Col + squareSide);
                    if (points.Contains(bottomLeft) && points.Contains(bottomRight))
                    {
                        answer++;
                    }
                }
            }
        }
        return answer.ToString();
    }

    public string Part2()
    {
        var grid = new Grid(input, '.');
        var pointsList = grid.Iterate().Where(x => x.Value == '#').Select(x => x.Position).ToArray();
        var pointsSet = pointsList.ToHashSet();
        int counter = 0;
        for (int i = 0; i < pointsList.Length; i++)
        {
            for (int j = 0; j < pointsList.Length; j++)
            {
                if (i == j) continue;
                var pointI = pointsList[i];
                var pointJ = pointsList[j];
                var edgeIJ = pointJ - pointI;
                var nextEdge = edgeIJ.RotatedRight(); // arbitrary rotation, could be Left
                var pointK = pointI + nextEdge;
                var pointL = pointJ + nextEdge;
                if (pointsSet.Contains(pointK) && pointsSet.Contains(pointL))
                {
                    counter++;
                }
            }
        }
        Debug.Assert(counter % 4 == 0);
        var answer = counter / 4;
        return answer.ToString();
    }
}
