using UnityEngine;

namespace Ritualfall
{
public abstract class ScreenController<TView> : MonoBehaviour where TView : ScreenView
{
    [SerializeField]
    private TView _view;

    protected TView View => _view;

    public void Show()
    {
        _view.Show();
        OnShow();
    }

    protected virtual void OnShow() { }

    public void Hide()
    {
        _view.Hide();
        OnHide();
    }

    protected virtual void OnHide() { }
}
}