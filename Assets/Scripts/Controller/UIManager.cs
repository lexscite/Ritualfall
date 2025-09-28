using System.Collections.Generic;
using UnityEngine;

namespace Ritualfall
{
public class UIManager : MonoBehaviour
{
    [SerializeField]
    private List<ScreenController> _screenControllers;

    private Dictionary<string, ScreenController> _idToController;
    private ScreenController _currentScreenController;

    private void Awake()
    {
        _idToController = new Dictionary<string, ScreenController>();

        foreach (var controller in _screenControllers)
        {
            _idToController.Add(controller.Id, controller);
        }
    }

    public void ShowScreen(string id)
    {
        if (_currentScreenController != null)
        {
            _currentScreenController.Hide();
        }

        _currentScreenController = _idToController[id];
        _currentScreenController.Show();
    }
}
}