using System;

namespace Ritualfall
{
public class GameOverScreenController : ScreenController<GameOverScreenView>
{
    public event Action RetryRequested;
    public event Action MainMenuRequested;

    private SessionSummary _summary;

    private void Start()
    {
        View.RetryRequested += OnRetryRequested;
        View.MainMenuRequested += OnMainMenuRequested;
    }

    private void OnDestroy()
    {
        View.RetryRequested -= OnRetryRequested;
        View.MainMenuRequested -= OnMainMenuRequested;
    }

    public void SetSummary(SessionSummary sessionSummary) { _summary = sessionSummary; }

    protected override void OnShow() { View.UpdateScore(_summary.Score); }

    private void OnRetryRequested() { RetryRequested?.Invoke(); }

    private void OnMainMenuRequested() { MainMenuRequested?.Invoke(); }
}
}