using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using VContainer;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Ritualfall
{
public class SessionView : ScreenView
{
    public event Action<StackSlotView> SlotViewTriggered;

    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private AltarView _altarView;

    [SerializeField]
    private Transform _slotsContainer;

    [SerializeField]
    private List<StackSlotView> _slotViews;

    [Inject]
    private CameraManager _cameraManager;

    private void Start()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;

        _altarView.BlendState(0f);
        _altarView.ToggleParticles(false);

        foreach (var slotView in _slotViews)
        {
            slotView.Triggered += OnSlotViewTriggered;
        }
    }

    public override void Show()
    {
        _canvasGroup.interactable = false;
        _canvasGroup.alpha = 0f;
        _cameraManager.MoveTo(_cameraWaypoint.position, _cameraWaypoint.rotation, 3f);

        DOTween.Sequence()
            .Pause()
            .AppendInterval(3f)
            .Append(_canvasGroup.DOFade(1f, 1.5f))
            .OnComplete(() => { _canvasGroup.interactable = true; })
            .Play();
    }

    public override void Hide()
    {
        _canvasGroup.interactable = false;

        DOTween.Sequence()
            .Pause()
            .Append(_canvasGroup.DOFade(0f, 1.5f))
            .Play();
    }

    public void ResetGrid(int size)
    {
        for (var i = 0; i < _slotViews.Count; i++)
        {
            var slotView = _slotViews[i];
            slotView.SetActive(i % size == 0);
        }
    }

    public async UniTask PlayRoundEndSequenceAsync()
    {
        var sequence = DOTween.Sequence().Pause();

        sequence
            .Append(DOVirtual.Float(0, 1, 1f, _altarView.BlendState))
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(true)))
            .AppendInterval(1f)
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(false)))
            .Append(DOVirtual.Float(1, 0, 1f, _altarView.BlendState))
            .Play();

        await sequence.AsyncWaitForCompletion().AsUniTask();
    }

    private void OnSlotViewTriggered(StackSlotView slotView) { SlotViewTriggered?.Invoke(slotView); }

    #if UNITY_EDITOR
    [ContextMenu("Rebuild")]
    private void Editor_Rebuild()
    {
        _slotViews.Clear();

        foreach (var slotView in _slotsContainer.GetComponentsInChildren<StackSlotView>(true))
        {
            _slotViews.Add(slotView);
        }

        EditorUtility.SetDirty(this);
    }
    #endif
}
}