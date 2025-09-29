using UnityEngine;
using VContainer;

namespace Ritualfall
{
public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameConfig _config;

    [Inject]
    private MainMenuScreenController _mainMenuScreenController;

    [Inject]
    private SessionScreenController _sessionScreenController;

    [Inject]
    private GameOverScreenController _gameOverScreenController;

    [Inject]
    private UIManager _uiManager;

    private void Start()
    {
        if (!_config.Validate())
        {
            Debug.LogError("Invalid game config");
        }

        Application.targetFrameRate = _config.TargetFrameRate;

        _mainMenuScreenController.SessionRequested += StartSession;
        _sessionScreenController.GameOver += GameOver;
        _gameOverScreenController.RetryRequested += Retry;
        _gameOverScreenController.MainMenuRequested += ReturnToMainMenu;

        _uiManager.ShowScreen("MainMenu");
    }

    private void OnDestroy()
    {
        _mainMenuScreenController.SessionRequested -= StartSession;
        _sessionScreenController.GameOver -= GameOver;
        _gameOverScreenController.RetryRequested -= Retry;
        _gameOverScreenController.MainMenuRequested -= ReturnToMainMenu;
    }

    private void StartSession()
    {
        _sessionScreenController.StartNewSession(_config.Session);
        _uiManager.ShowScreen("Session");
    }

    private void GameOver(SessionSummary summary)
    {
        _gameOverScreenController.SetSummary(summary);
        _uiManager.ShowScreen("GameOver");
    }

    private void Retry() { StartSession(); }

    private void ReturnToMainMenu() { _uiManager.ShowScreen("MainMenu"); }
}
}