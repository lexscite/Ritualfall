using UnityEngine;

namespace Ritualfall
{
public abstract class ScreenView : MonoBehaviour
{
    [SerializeField]
    private Canvas _canvas;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    protected CanvasGroup CanvasGroup => _canvasGroup;

    public void Show()
    {
        CanvasGroup.interactable = false;
        CanvasGroup.alpha = 0f;
        SetCanvasActive(true);

        OnShow();
    }

    protected virtual void OnShow() { }

    public void Hide()
    {
        CanvasGroup.interactable = false;

        OnHide();
    }

    protected virtual void OnHide() { }

    protected virtual void Awake()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;

        _canvas.enabled = true;
        SetCanvasActive(false);
    }

    protected void SetCanvasActive(bool active) { _canvas.gameObject.SetActive(active); }
}
}