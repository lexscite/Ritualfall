using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Ritualfall
{
public class GridCellView : MonoBehaviour
{
    public event Action<GridCellView> Triggered;

    [SerializeField]
    private MeshRenderer _meshRenderer;

    [SerializeField]
    private Collider _collider;

    [SerializeField]
    private CollisionTriggerListener _collisionTriggerListener;

    [SerializeField]
    private Transform _tokenContainer;

    private Transform _transform;
    private Color _defaultColor;

    public TokenView Token { get; private set; }

    public bool IsOccupied => Token != null;

    public Vector2Int GridPosition { get; private set; }

    public void Init(int x, int y) { GridPosition = new Vector2Int(x, y); }

    private void Start()
    {
        _transform = transform;
        _defaultColor = _meshRenderer.material.color;

        _collisionTriggerListener.TriggerEnter += OnCollisionTriggerEnter;
    }

    public void SetActive(bool active)
    {
        _meshRenderer.material.color = active ? _defaultColor : Color.clear;
        _collider.enabled = active;
    }

    public async UniTask PlaceTokenAsync(TokenView tokenView)
    {
        if (IsOccupied)
        {
            Debug.LogError("Trying to place the token in already occupied cell");
            return;
        }

        Token = tokenView;
        Token.SetParent(_tokenContainer);
        await Token.MoveToAsync(_transform.position, 0.5f);
    }

    public void ClearToken() { Token = null; }

    public void Reset() { _meshRenderer.material.color = _defaultColor; }

    private void OnCollisionTriggerEnter(Collider other)
    {
        _meshRenderer.material.color = new Color(0.98f, 1f, 0f, 0.05f);
        Triggered?.Invoke(this);
    }
}
}