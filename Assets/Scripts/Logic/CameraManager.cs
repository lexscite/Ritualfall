using DG.Tweening;
using UnityEngine;

namespace Ritualfall
{
public class CameraManager : MonoBehaviour
{
    [SerializeField]
    private Camera _camera;

    [SerializeField]
    private Transform _startWaypoint;

    private Transform _cameraTransform;

    private void Awake() { _cameraTransform = _camera.transform; }

    private void Start() { _cameraTransform.position = _startWaypoint.position; }

    public void MoveAndRotateTo(Vector3 position, Quaternion rotation, float duration)
    {
        MoveTo(position, duration);
        RotateTo(rotation, duration);
    }

    private void MoveTo(Vector3 position, float duration)
    {
        _cameraTransform.DOMove(position, duration).SetEase(Ease.InOutCubic);
    }

    private void RotateTo(Quaternion rotation, float duration)
    {
        _cameraTransform.DORotateQuaternion(rotation, duration).SetEase(Ease.InOutCubic);
    }
}
}