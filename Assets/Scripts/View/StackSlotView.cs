using UnityEngine;
using UnityEngine.Serialization;

namespace Ritualfall
{
public class StackSlotView : MonoBehaviour
{
    [FormerlySerializedAs("_collisionListener")]
    [SerializeField]
    private StackSlotTokenCollisionListener _tokenCollisionListener;

    private void Start() { _tokenCollisionListener.Triggered += OnTokenEnter; }

    private void OnTokenEnter(TokenView tokenView) { }
}
}