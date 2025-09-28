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


    private void Start()
    {
        _mainMenuController.Init(StartSession);

        _mainMenuController.Show();
    }

    private void StartSession()
    {
        _mainMenuController.Hide();
        _sessionController.Show();
        _sessionController.StartNewSession(_config.StackSize);
    }
}
}