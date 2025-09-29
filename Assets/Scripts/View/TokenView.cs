using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace Ritualfall
{
public class TokenView : MonoBehaviour
{
    private static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private Rigidbody _rb;

    private Transform _transform;

    public int ColorIndex { get; private set; }

    private void Start() { _transform = transform; }

    public void SetParent(Transform parent) { _transform.SetParent(parent); }

    public void SetColor(int colorIndex, Color color)
    {
        ColorIndex = colorIndex;
        _meshRenderer.material.color = color;
    }

    public void SetPhysicsActive(bool active)
    {
        _rb.isKinematic = !active;
        _rb.detectCollisions = active;
    }

    public void Detach() { SetParent(null); }

    public void SetVelocities(Vector3 velocity, Vector3 angularVelocity)
    {
        _rb.linearVelocity = velocity;
        _rb.angularVelocity = angularVelocity;
    }

    public async UniTask PlayDeathSequenceAsync(ParticleSystem particlePrefab)
    {
        const float dur = 2f;

        Instantiate(particlePrefab, _transform.position, Quaternion.identity);

        var sequence = DOTween.Sequence()
            .Append(_transform.DOScale(0f, dur).SetEase(Ease.InQuad))
            .Join(_meshRenderer.material.DOColor(new Color(0.28f, 0.5f, 0.2f), Emission, dur * 0.5f));

        await sequence.AsyncWaitForCompletion().AsUniTask();
        Destroy(gameObject);
    }

    public async UniTask MoveToAsync(Vector3 position, float duration)
    {
        await _transform.DOMove(position, duration).AsyncWaitForCompletion().AsUniTask();
    }
}
}