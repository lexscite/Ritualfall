using System;
using UnityEngine;

namespace Ritualfall
{
public class StackSlotView : MonoBehaviour
{
    public event Action<StackSlotView> Triggered;

    [SerializeField]
    private StackSlotView _next;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private Collider _collider;

    [SerializeField]
    private CollisionTriggerListener _collisionTriggerListener;

    private Transform _transform;
    private Color _defaultColor;

    public StackSlotView Next => _next;

    private void Start()
    {
        _transform = transform;
        _defaultColor = _meshRenderer.material.color;

        _collisionTriggerListener.Triggered += OnCollisionTriggered;
    }

    public void SetActive(bool active)
    {
        _meshRenderer.material.color = active ? _defaultColor : Color.clear;
        _collider.enabled = active;
    }

    public Vector3 GetPosition() { return _transform.position; }

    public void Reset() { _meshRenderer.material.color = _defaultColor; }

    private void OnCollisionTriggered(TokenView tokenView)
    {
        _meshRenderer.material.color = new Color(0.98f, 1f, 0f, 0.05f);
        Triggered?.Invoke(this);
    }
}
}