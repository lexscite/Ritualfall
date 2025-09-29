using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace Ritualfall
{
public class SessionScreenController : ScreenController<SessionScreenView>
{
    public event Action<SessionSummary> GameOver;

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

    [Inject]
    private CameraManager _cameraManager;

    private SessionConfig _config;
    private State _state;
    private int _score;
    private Grid _grid;
    private TokenView _tokenView;

    private void Start()
    {
        View.CellViewTriggered += OnCellViewTriggered;
        View.Tapped += OnTapped;
    }

    private void OnTapped()
    {
        if (_state == State.Swinging)
        {
            _state = State.Falling;
            DetachToken();
        }
    }

    private void OnDestroy() { View.CellViewTriggered -= OnCellViewTriggered; }

    private void Update()
    {
        if (_state == State.Swinging) _pendulumView.AddTime(Time.deltaTime);
    }

    protected override void OnShow()
    {
        _cameraManager.MoveAndRotateTo(View.CameraWaypoint.position, View.CameraWaypoint.rotation, 3f);
    }

    public void StartNewSession(SessionConfig sessionConfig)
    {
        _config = sessionConfig;
        _grid = new Grid(sessionConfig.GridSize);
        _score = 0;
        View.SetupSession(_grid.Size);
        View.UpdateScore(_score);
        View.UpdateAvailableCells(_grid.GetAvailableRows());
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
        View.UpdateAvailableCells(_grid.GetAvailableRows());

        _state = State.Swinging;
    }

    private async UniTaskVoid EndRoundAsync(GridCellView hitCellView)
    {
        _tokenView.SetPhysicsActive(false);

        if (hitCellView != null)
        {
            if (hitCellView.IsOccupied && hitCellView.GridPosition.y == _grid.Size - 1)
            {
                DestroyToken();
                ThrowGameOver(GameOverReason.HitOccupied);
                return;
            }

            var colorIndex = _tokenView.ColorIndex;
            _grid.SetColor(hitCellView.GridPosition, colorIndex);
            await hitCellView.PlaceTokenAsync(_tokenView);

            var matches = _grid.CheckMatches();
            while (matches.Count > 0)
            {
                var roundScore = 0;
                foreach (var match in matches)
                {
                    roundScore += _config.ColorScorePoints[match.ColorIndex];
                }

                _score += roundScore;
                View.UpdateScore(_score);

                await View.PlayScoreCollectionSequenceAsync(matches);

                _grid.DestroyMatches(matches);

                var gravityMoves = _grid.ApplyGravity();
                if (gravityMoves.Count > 0)
                {
                    await View.ApplyMovesAsync(gravityMoves);
                }

                matches = _grid.CheckMatches();
            }
        }

        if (_grid.CheckFullness())
        {
            DestroyToken();
            ThrowGameOver(GameOverReason.Full);
            return;
        }

        StartNewRound();
    }

    private void CreateToken()
    {
        _tokenView = Instantiate(_tokenViewPrefab, _pendulumView.GetTokenContainer());
        var colorIndex = Random.Range(0, _config.Colors.Count);
        _tokenView.SetColor(colorIndex, _config.Colors[colorIndex]);
    }

    private void DetachToken()
    {
        _tokenView.Detach();
        _tokenView.SetPhysicsActive(true);
        _tokenView.SetVelocities(_pendulumView.Velocity, _pendulumView.AngularVelocity);
    }

    private void DestroyToken()
    {
        if (_tokenView != null) Destroy(_tokenView.gameObject);
    }

    private void ThrowGameOver(GameOverReason reason)
    {
        _state = State.None;

        View.CleanUp();
        var summary = new SessionSummary(_score, reason);
        GameOver?.Invoke(summary);
    }

    private void OnCellViewTriggered(GridCellView view)
    {
        if (_state != State.Falling)
        {
            Debug.LogError($"State \"{State.Falling}\" expected. Current state: {_state}");
            return;
        }

        _state = State.Hit;

        EndRoundAsync(view).Forget();
    }
}
}