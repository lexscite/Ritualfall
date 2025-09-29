using UnityEngine;

namespace Ritualfall
{
[CreateAssetMenu(menuName = "Config/SessionConfig")]
public class GameConfig : ScriptableObject
{
    [SerializeField]
    private SessionConfig _sessionConfig;

    public SessionConfig Session => _sessionConfig;

    public bool Validate() { return _sessionConfig.Validate(); }
}
}