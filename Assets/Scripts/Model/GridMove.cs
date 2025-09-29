using UnityEngine;

namespace Ritualfall
{
public class GridMove
{
    public readonly Vector2Int From;
    public readonly Vector2Int To;
    public readonly float ColorIndex;

    public GridMove(Vector2Int from, Vector2Int to, float colorIndex)
    {
        From = from;
        To = to;
        ColorIndex = colorIndex;
    }
}
}