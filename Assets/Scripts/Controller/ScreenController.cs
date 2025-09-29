using UnityEngine;

namespace Ritualfall
{
public abstract class ScreenController : MonoBehaviour
{
    [SerializeField]
    private string _id;

    [SerializeField]
    private Canvas _canvas;

    public string Id => _id;

    private void Awake()
    {
        _canvas.enabled = true;
        _canvas.gameObject.SetActive(true);
    }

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