using UnityEngine;

namespace Ritualfall
{
public class TokenView : MonoBehaviour
{
    [SerializeField]
    private Rigidbody _rb;

    public void SetPhysicsActive(bool active)
    {
        _rb.isKinematic = !active;
        _rb.detectCollisions = active;
    }
}
}