using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ritualfall
{
public class MainMenuView : ScreenView
{
    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private Button _startButton;

    private Action _onStartButtonClicked;
    private Action<float> _onFade;

    public Transform CameraWaypoint => _cameraWaypoint;

    private void Start()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;

        _startButton.onClick.AddListener(OnStartButtonClicked);
    }

    private void OnDestroy() { _startButton.onClick.RemoveListener(OnStartButtonClicked); }

    public void Init(Action onStartButtonClicked, Action<float> onFade)
    {
        _onStartButtonClicked = onStartButtonClicked;
        _onFade = onFade;
    }

    public override void Show()
    {
        _canvasGroup.interactable = false;
        _canvasGroup.alpha = 0f;

        DOTween.Sequence()
            .AppendInterval(3f)
            .Append(_canvasGroup.DOFade(1f, 1.5f))
            .Join(DOVirtual.Float(0, 1, 1f, _onFade.Invoke))
            .OnComplete(() => { _canvasGroup.interactable = true; })
            .Play();
    }

    public override void Hide()
    {
        _canvasGroup.interactable = false;

        DOTween.Sequence()
            .Append(_canvasGroup.DOFade(0f, 1.5f))
            .Join(DOVirtual.Float(1, 0, 1f, _onFade.Invoke))
            .Play();
    }

    private void OnStartButtonClicked() { _onStartButtonClicked?.Invoke(); }
}
}