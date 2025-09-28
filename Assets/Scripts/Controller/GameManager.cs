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
    private UIManager _uiManager;

    private void Start()
    {
        _mainMenuController.Init(StartSession);
        _uiManager.ShowScreen("MainMenu");
    }

    private void StartSession()
    {
        _sessionController.StartNewSession(_config.Session);
        _uiManager.ShowScreen("Session");
    }
}
}