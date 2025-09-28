using UnityEngine;

namespace Ritualfall
{
public abstract class ScreenController : MonoBehaviour
{
    [SerializeField]
    private string _id;

    public string Id => _id;

    public abstract void Show();

    public abstract void Hide();
}

public abstract class ScreenController<TView> : ScreenController where TView : ScreenView
{
    [SerializeField]
    private TView _view;

    protected TView View => _view;

    public sealed override void Show()
    {
        _view.Show();
        OnShow();
    }

    protected virtual void OnShow() { }

    public sealed override void Hide()
    {
        _view.Hide();
        OnHide();
    }

    protected virtual void OnHide() { }
}
}