using UnityEngine;

namespace Ritualfall
{
public class GridMove
{
    public readonly Vector2Int From;
    public readonly Vector2Int To;

    public GridMove(Vector2Int from, Vector2Int to)
    {
        From = from;
        To = to;
    }
}
}