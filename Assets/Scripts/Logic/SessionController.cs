using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Ritualfall
{
public class SessionController : ScreenController<SessionView>
{
    private enum State
    {
        None = 0,
        Swinging = 1,
        Falling = 2,
        Hit = 3,
    }

    [SerializeField]
    private TokenView _tokenViewPrefab;

    [SerializeField]
    private PendulumView _pendulumView;

    [SerializeField]
    private AltarView _altarView;

    [SerializeField]
    private List<StackSlotView> _slotViews;

    private State _state;
    private TokenView _tokenView;

    private void Start()
    {
        foreach (var slotView in _slotViews)
        {
            slotView.Triggered += OnSlotViewTriggered;
        }

        _altarView.BlendState(0f);
        _altarView.ToggleParticles(false);
    }

    private void Update()
    {
        if (_state == State.Swinging)
        {
            _pendulumView.AddTime(Time.deltaTime);
            if (Input.GetMouseButtonDown(0))
            {
                _state = State.Falling;
                DetachToken();
            }
        }
    }

    public void StartNewSession(int size)
    {
        for (var i = 0; i < _slotViews.Count; i++)
        {
            var slotView = _slotViews[i];
            slotView.SetActive(i % size == 0);
        }

        StartNewRound();
    }

    private void StartNewRound()
    {
        _tokenView = Instantiate(_tokenViewPrefab, _pendulumView.GetTokenContainer());
        _tokenView.SetPhysicsActive(false);
        _pendulumView.Restart(Random.Range(2.5f, 4.5f), Random.Range(8f, 12f), Random.Range(0.2f, 0.3f));
        _state = State.Swinging;
    }

    private void EndRound(Action callback, StackSlotView slotView)
    {
        var sequence = DOTween.Sequence().Pause();

        if (slotView != null)
        {
            sequence.Append(DOVirtual.Vector3(_tokenView.GetPosition(),
                    slotView.GetPosition(),
                    1f,
                    _tokenView.SetPosition))
                .AppendInterval(0.5f);
        }

        sequence
            .Append(DOVirtual.Float(0, 1, 1f, _altarView.BlendState))
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(true)))
            .AppendInterval(1f)
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(false)))
            .Append(DOVirtual.Float(1, 0, 1f, _altarView.BlendState))
            .AppendCallback(callback.Invoke)
            .Play();
    }

    private void DetachToken()
    {
        _tokenView.Detach();
        _tokenView.SetPhysicsActive(true);
        _tokenView.SetVelocities(_pendulumView.Velocity, _pendulumView.AngularVelocity);
    }

    private void OnSlotViewTriggered(StackSlotView slotView)
    {
        if (_state != State.Falling)
        {
            Debug.LogError($"State \"{State.Falling}\" expected.");
            return;
        }

        _state = State.Hit;

        _tokenView.SetPhysicsActive(false);

        if (slotView.Next == null)
        {
            Destroy(_tokenView.gameObject);
            EndRound(StartNewRound, null);
        }
        else
        {
            slotView.SetActive(false);
            slotView.Next.SetActive(true);
            EndRound(StartNewRound, slotView);
        }
    }
}
}