using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Ritualfall
{
public class GameOverView : ScreenView
{
    public event Action RetryRequested;
    public event Action MainMenuRequested;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private Button _retryButton;

    [SerializeField]
    private Button _mainMenuButton;

    private void Start()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;

        _retryButton.onClick.AddListener(OnRetryButtonClicked);
        _mainMenuButton.onClick.AddListener(OnMainMenuButtonClicked);
    }

    private void OnDestroy()
    {
        _retryButton.onClick.RemoveListener(OnRetryButtonClicked);
        _mainMenuButton.onClick.RemoveListener(OnMainMenuButtonClicked);
    }

    public override void Show()
    {
        _canvasGroup.interactable = false;
        _canvasGroup.alpha = 0f;

        DOTween.Sequence()
            .Pause()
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

    private void OnRetryButtonClicked() { RetryRequested?.Invoke(); }

    private void OnMainMenuButtonClicked() { MainMenuRequested?.Invoke(); }
}
}