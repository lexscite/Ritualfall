using System;
using DG.Tweening;
using UnityEngine;
using VContainer;

namespace Ritualfall
{
public class MainMenuScreenController : ScreenController<MainMenuScreenView>
{
    public event Action SessionRequested;

    [SerializeField]
    private AltarView _altarView;

    [Inject]
    private CameraManager _cameraManager;

    private void Start() { View.StartButtonClicked += OnStartButtonClicked; }

    private void OnDestroy() { View.StartButtonClicked -= OnStartButtonClicked; }

    protected override void OnShow()
    {
        _cameraManager.MoveAndRotateTo(View.CameraWaypoint.position, View.CameraWaypoint.rotation, 3f);

        DOTween.Sequence()
            .AppendInterval(3f)
            .Append(DOVirtual.Float(0f, 1f, 1f, _altarView.BlendState));
    }

    protected override void OnHide()
    {
        base.OnHide();

        DOTween.Sequence()
            .AppendInterval(3f)
            .Append(DOVirtual.Float(_altarView.StateValue, 0f, 1f, _altarView.BlendState));
    }

    private void OnStartButtonClicked() { SessionRequested?.Invoke(); }
}
}