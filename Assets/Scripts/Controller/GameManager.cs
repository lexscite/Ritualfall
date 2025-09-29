using UnityEngine;
using VContainer;

namespace Ritualfall
{
public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameConfig _config;

    [Inject]
    private MainMenuController _mainMenuController;

    [Inject]
    private SessionController _sessionController;

    [Inject]
    private GameOverController _gameOverController;

    [Inject]
    private UIManager _uiManager;

    private void Start()
    {
        if (!_config.Validate())
        {
            Debug.LogError("Invalid game config");
        }

        _mainMenuController.Init(StartSession);
        _sessionController.Init(GameOver);
        _gameOverController.Init(Retry, ReturnToMainMenu);

        _uiManager.ShowScreen("MainMenu");

        // StartSession();
    }

    private void StartSession()
    {
        _sessionController.StartNewSession(_config.Session);
        _uiManager.ShowScreen("Session");
    }

    private void GameOver(SessionSummary summary) { _uiManager.ShowScreen("GameOver"); }

    private void Retry() { StartSession(); }

    private void ReturnToMainMenu() { _uiManager.ShowScreen("MainMenu"); }
}
}