using System.Collections.Generic;
using System.Linq;

namespace Ritualfall
{
public class GridMatch
{
    public readonly int ColorIndex;
    public readonly IReadOnlyList<(int x, int y)> Cells;

    public GridMatch(int colorIndex, IEnumerable<(int x, int y)> cells)
    {
        ColorIndex = colorIndex;
        Cells = cells.ToList();
    }
}
}