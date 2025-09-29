using System;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Ritualfall
{
public class GameOverScreenView : ScreenView
{
    public event Action RetryRequested;
    public event Action MainMenuRequested;

    [SerializeField]
    private Button _btnRetry;

    [SerializeField]
    private Button _btnMainMenu;

    [SerializeField]
    private TMP_Text _tmpScore;

    private void Start()
    {
        _btnRetry.onClick.AddListener(OnRetryButtonClicked);
        _btnMainMenu.onClick.AddListener(OnMainMenuButtonClicked);
    }

    private void OnDestroy()
    {
        _btnRetry.onClick.RemoveListener(OnRetryButtonClicked);
        _btnMainMenu.onClick.RemoveListener(OnMainMenuButtonClicked);
    }

    protected override void OnShow()
    {
        DOTween.Sequence()
            .Pause()
            .Append(CanvasGroup.DOFade(1f, 1.5f))
            .OnComplete(() => { CanvasGroup.interactable = true; })
            .Play();
    }

    protected override void OnHide()
    {
        DOTween.Sequence()
            .Pause()
            .Append(CanvasGroup.DOFade(0f, 1.5f))
            .OnComplete(() => { SetCanvasActive(false); })
            .Play();
    }

    public void UpdateScore(int score) { _tmpScore.text = score.ToString(CultureInfo.InvariantCulture); }

    private void OnRetryButtonClicked() { RetryRequested?.Invoke(); }

    private void OnMainMenuButtonClicked() { MainMenuRequested?.Invoke(); }
}
}