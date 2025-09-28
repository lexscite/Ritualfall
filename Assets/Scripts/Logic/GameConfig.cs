using UnityEngine;

namespace Ritualfall
{
[CreateAssetMenu(menuName = "Config/SessionConfig")]
public class GameConfig : ScriptableObject
{
    [SerializeField]
    private int _stackSize;

    public int StackSize => _stackSize;
}
}