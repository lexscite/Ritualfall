using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Ritualfall
{
public class TokenView : MonoBehaviour
{
    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private Rigidbody _rb;

    private int _colorIndex;
    private Transform _transform;

    private void Start() { _transform = transform; }

    public void SetColor(int colorIndex, Color color)
    {
        _colorIndex = colorIndex;
        _meshRenderer.material.color = color;
    }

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