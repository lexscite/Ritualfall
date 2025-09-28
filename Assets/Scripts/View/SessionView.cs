using System;
using DG.Tweening;
using UnityEngine;
using VContainer;

namespace Ritualfall
{
public class SessionView : ScreenView
{
    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Inject]
    private CameraManager _cameraManager;

    private void Start()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;
    }

    public override void Show()
    {
        _canvasGroup.interactable = false;
        _canvasGroup.alpha = 0f;
        _cameraManager.MoveToWaypoint(_cameraWaypoint, 3f);

        DOTween.Sequence()
            .Pause()
            .AppendInterval(3f)
            .Append(_canvasGroup.DOFade(1f, 1.5f))
            .OnComplete(() => { _canvasGroup.interactable = true; })
            .Play();
    }

    public override void Hide()
    {
        _canvasGroup.interactable = false;

        DOTween.Sequence()
            .Pause()
            .Append(_canvasGroup.DOFade(0f, 1.5f))
            .Play();
    }
}
}