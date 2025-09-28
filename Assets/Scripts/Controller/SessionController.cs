using Cysharp.Threading.Tasks;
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

    private SessionConfig _config;
    private State _state;
    private TokenView _tokenView;

    private void Start() { View.SlotViewTriggered += OnSlotViewTriggered; }

    private void OnDestroy() { View.SlotViewTriggered -= OnSlotViewTriggered; }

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

    public void StartNewSession(SessionConfig sessionConfig)
    {
        _config = sessionConfig;
        View.ResetGrid(sessionConfig.GridSize);
        StartNewRound();
    }

    private void StartNewRound()
    {
        CreateToken();
        _tokenView.SetPhysicsActive(false);

        var length = Random.Range(_config.LengthMinMax.x, _config.LengthMinMax.y);
        var gravity = Random.Range(_config.GravityMinMax.x, _config.GravityMinMax.y);
        var amplitude = Random.Range(_config.AmplitudeMinMax.x, _config.AmplitudeMinMax.y);
        _pendulumView.Restart(length, gravity, amplitude, _config.MaxSwingWidth);
        _state = State.Swinging;
    }

    private void CreateToken()
    {
        _tokenView = Instantiate(_tokenViewPrefab, _pendulumView.GetTokenContainer());
        var colorIndex = Random.Range(0, _config.Colors.Count);
        _tokenView.SetColor(colorIndex, _config.Colors[colorIndex]);
    }

    private async UniTaskVoid EndRoundAsync(StackSlotView slotView)
    {
        _tokenView.SetPhysicsActive(false);

        if (slotView.Next == null)
        {
            Destroy(_tokenView.gameObject);
        }
        else
        {
            slotView.SetActive(false);
            slotView.Next.SetActive(true);
        }

        if (slotView != null)
        {
            await _tokenView.MoveToAsync(slotView.GetPosition(), 1f);
        }

        await View.PlayRoundEndSequenceAsync();
        StartNewRound();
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
            Debug.LogError($"State \"{State.Falling}\" expected. Current state: {_state}");
            return;
        }

        _state = State.Hit;

        EndRoundAsync(slotView).Forget();
    }
}
}