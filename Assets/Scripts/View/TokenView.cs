using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Ritualfall
{
public class TokenView : MonoBehaviour
{
    [SerializeField]
    private Rigidbody _rb;

    private Transform _transform;

    private void Start() { _transform = transform; }

    public Vector3 GetPosition() => _transform.position;

    public void SetPosition(Vector3 position) => _transform.position = position;

    public void SetPhysicsActive(bool active)
    {
        _rb.isKinematic = !active;
        _rb.detectCollisions = active;
    }

    public void Detach() { _transform.SetParent(null); }

    public void SetVelocities(Vector3 velocity, Vector3 angularVelocity)
    {
        _rb.linearVelocity = velocity;
        _rb.angularVelocity = angularVelocity;
    }

    public async UniTask MoveToAsync(Vector3 position, float duration)
    {
        await _transform.DOMove(position, duration).AsyncWaitForCompletion().AsUniTask();
    }
}
}