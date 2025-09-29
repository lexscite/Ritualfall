using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ritualfall
{
public class MainMenuScreenView : ScreenView
{
    public event Action StartButtonClicked;

    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private Button _btnStart;

    public Transform CameraWaypoint => _cameraWaypoint;

    private void Start() { _btnStart.onClick.AddListener(OnStartButtonClicked); }

    private void OnDestroy() { _btnStart.onClick.RemoveListener(OnStartButtonClicked); }

    protected override void OnShow()
    {
        DOTween.Sequence()
            .AppendInterval(2f)
            .Append(CanvasGroup.DOFade(1f, 1.5f))
            .OnComplete(() => { CanvasGroup.interactable = true; })
            .Play();
    }

    protected override void OnHide()
    {
        DOTween.Sequence()
            .Append(CanvasGroup.DOFade(0f, 1.5f))
            .OnComplete(() => { SetCanvasActive(false); })
            .Play();
    }

    private void OnStartButtonClicked() { StartButtonClicked?.Invoke(); }
}
}