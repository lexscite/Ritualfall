using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace Ritualfall
{
public class Grid
{
    public readonly int Size;

    private readonly int[,] _cells;

    public Grid(int size)
    {
        Size = size;
        _cells = new int[Size, Size];

        // _cells = new[,] { { 1, 1, 1 }, { 0, 1, 0 }, { 0, 1, 0 } };
        // var matches = CheckMatches(1);

        for (var x = 0; x < Size; x++)
        {
            for (var y = 0; y < Size; y++)
            {
                _cells[x, y] = -1;
            }
        }
    }

    public bool IsEmpty(int i) { return GetColor(i) < 0; }

    public bool IsEmpty(int x, int y) { return GetColor(x, y) < 0; }

    private int GetColor(int i) { return _cells[i / Size, i % Size]; }

    private int GetColor(int x, int y) { return _cells[x, y]; }

    public void SetColor(Vector2Int position, int colorIndex)
    {
        _cells[position.x, position.y] = colorIndex;
        Debug.Log($"Color ({colorIndex}) set for ({position.x} {position.y})");
    }

    public int[] GetAvailableRows()
    {
        var result = new int[Size];

        for (var x = 0; x < Size; x++)
        {
            for (var y = Size - 1; y >= 0; y--)
            {
                if (!IsEmpty(x, y))
                {
                    result[x] = y + 1 < Size ? y + 1 : y;
                    break;
                }
            }
        }

        return result;
    }

    public List<GridMatch> CheckMatches()
    {
        var matches = new List<GridMatch>();

        int[,] directions = { { 1, 0 }, { 0, 1 }, { 1, 1 }, { -1, 1 } };

        for (var x = 0; x < Size; x++)
        {
            for (var y = 0; y < Size; y++)
            {
                var cellColor = _cells[x, y];
                if (cellColor < 0) continue;

                for (var d = 0; d < 4; d++)
                {
                    var dx = directions[d, 0];
                    var dy = directions[d, 1];

                    var tempCells = new List<(int, int)> { (x, y) };
                    var matched = true;

                    for (var step = 1; step < Size; step++)
                    {
                        var nx = x + dx * step;
                        var ny = y + dy * step;

                        if (nx < 0 || nx >= Size || ny < 0 || ny >= Size || _cells[nx, ny] != cellColor)
                        {
                            matched = false;
                            break;
                        }

                        tempCells.Add((nx, ny));
                    }

                    if (matched)
                    {
                        if (!matches.Any(l => l.Cells.SequenceEqual(tempCells)))
                        {
                            var line = new GridMatch(cellColor, tempCells);
                            matches.Add(line);
                        }
                    }
                }
            }
        }

        return matches;
    }

    public void DestroyMatches(List<GridMatch> matches)
    {
        foreach (var match in matches)
        {
            foreach (var (x, y) in match.Cells)
            {
                if (_cells[x, y] >= 0) _cells[x, y] = -1;
            }
        }
    }

    public List<GridMove> ApplyGravity()
    {
        var moves = new List<GridMove>();

        for (var x = 0; x < Size; x++)
        {
            var writeY = 0;

            for (var y = 0; y < Size; y++)
            {
                if (_cells[x, y] >= 0)
                {
                    if (y != writeY)
                    {
                        moves.Add(new GridMove(new Vector2Int(x, y),
                            new Vector2Int(x, writeY),
                            _cells[x, y]));

                        _cells[x, writeY] = _cells[x, y];
                        _cells[x, y] = -1;
                    }
                    else
                    {
                        _cells[x, writeY] = _cells[x, y];
                    }

                    writeY++;
                }
            }
        }

        return moves;
    }

    public override string ToString()
    {
        var sb = new StringBuilder($"Grid ({Size}x{Size})");
        for (var y = Size - 1; y >= 0; y--)
        {
            sb.AppendLine();
            for (var x = 0; x < Size; x++)
            {
                sb.Append(_cells[x, y]);
            }
        }

        return sb.ToString();
    }
}
}