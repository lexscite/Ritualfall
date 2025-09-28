using System;
using UnityEngine;
using VContainer;

namespace Ritualfall
{
public class MainMenuController : ScreenController<MainMenuView>
{
    [SerializeField]
    private AltarView _altarView;

    [Inject]
    private CameraManager _cameraManager;

    public void Init(Action onStartButtonClicked) { View.Init(onStartButtonClicked, _altarView.BlendState); }

    protected override void OnShow() { _cameraManager.MoveToWaypoint(View.CameraWaypoint, 3f); }
}
}