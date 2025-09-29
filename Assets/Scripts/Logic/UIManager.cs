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
        var newController = _idToController[id];
        if (_currentScreenController == newController)
        {
            Debug.LogError("Trying to show same screen");
            return;
        }

        if (_currentScreenController != null)
        {
            _currentScreenController.Hide();
        }

        _currentScreenController = newController;
        _currentScreenController.Show();
    }
}
}