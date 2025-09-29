using UnityEngine;

namespace Ritualfall
{
[CreateAssetMenu(menuName = "Config/SessionConfig")]
public class GameConfig : ScriptableObject
{
    [SerializeField]
    private int _targetFrameRate = 60;

    [SerializeField]
    private SessionConfig _sessionConfig;

    public int TargetFrameRate => _targetFrameRate;

    public SessionConfig Session => _sessionConfig;

    public bool Validate() { return _sessionConfig.Validate(); }
}
}