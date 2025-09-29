using System;

namespace Ritualfall
{
public class GameOverController : ScreenController<GameOverView>
{
    private Action _onRetry;
    private Action _onMainMenu;

    public void Init(Action onRetry, Action onMainMenu)
    {
        _onRetry = onRetry;
        _onMainMenu = onMainMenu;
    }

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

    private void OnRetryRequested() { _onRetry(); }

    private void OnMainMenuRequested() { _onMainMenu(); }
}
}