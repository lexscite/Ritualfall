using System;
using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Ritualfall.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Ritualfall
{
public class SessionScreenView : ScreenView
{
    public event Action<GridCellView> CellViewTriggered;
    public event Action Tapped;

    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private TMP_Text _tmpScore;

    [SerializeField]
    private Button _btnTap;

    [SerializeField]
    private AltarView _altarView;

    [SerializeField]
    private ParticleSystem _psTokenDestroy;

    [SerializeField]
    private Transform _cellsContainer;

    [SerializeField]
    private List<GridCellView> _cellViews;

    private int _gridSize;
    private GridCellView[,] _cellViewsArr;

    public Transform CameraWaypoint => _cameraWaypoint;

    private void Start()
    {
        _btnTap.onClick.AddListener(OnTapButtonClicked);

        foreach (var view in _cellViews)
        {
            view.Triggered += OnCellViewTriggered;
        }
    }

    private void OnDestroy()
    {
        _btnTap.onClick.RemoveListener(OnTapButtonClicked);

        foreach (var view in _cellViews)
        {
            view.Triggered -= OnCellViewTriggered;
        }
    }

    protected override void OnShow()
    {
        DOTween.Sequence()
            .Pause()
            .AppendInterval(2f)
            .Append(CanvasGroup.DOFade(1f, 1.5f))
            .OnComplete(() => { CanvasGroup.interactable = true; })
            .Play();
    }

    protected override void OnHide()
    {
        DOTween.Sequence()
            .Pause()
            .Append(CanvasGroup.DOFade(0f, 1.5f))
            .OnComplete(() => { SetCanvasActive(false); })
            .Play();
    }

    public void SetupSession(int size)
    {
        _gridSize = size;

        _cellViewsArr = new GridCellView[_gridSize, _gridSize];
        for (var i = 0; i < _cellViews.Count; i++)
        {
            var view = _cellViews[i];
            var x = i / size;
            var y = i % size;

            view.Init(x, y);
            _cellViewsArr[x, y] = view;
        }

        CleanUp();
    }

    public void CleanUp()
    {
        foreach (var view in _cellViews)
        {
            if (view.IsOccupied)
            {
                Destroy(view.Token.gameObject);
                view.ClearToken();
            }
        }
    }

    public void UpdateScore(int score) { _tmpScore.text = score.ToString(CultureInfo.InvariantCulture); }

    public void UpdateAvailableCells(int[] availableRows)
    {
        for (var x = 0; x < _gridSize; x++)
        {
            var activeRow = availableRows[x];
            for (var y = 0; y < _gridSize; y++)
            {
                _cellViewsArr[x, y].SetActive(y == activeRow);
            }
        }
    }

    public async UniTask ApplyMovesAsync(List<GridMove> moves)
    {
        var buffer = new List<(TokenView token, GridCellView targetSlot)>();
        foreach (var move in moves)
        {
            var fromCellView = _cellViewsArr[move.From.x, move.From.y];
            var toCellView = _cellViewsArr[move.To.x, move.To.y];
            var token = fromCellView.Token;

            if (token == null)
            {
                Debug.LogError("Applying grid moves failed. Token is null.");
                continue;
            }

            fromCellView.ClearToken();
            buffer.Add((token, toCellView));
        }

        var moveTasks = new List<UniTask>();
        foreach (var (tokenView, targetCellView) in buffer)
        {
            targetCellView.ClearToken();
            moveTasks.Add(targetCellView.PlaceTokenAsync(tokenView));
        }

        await UniTask.WhenAll(moveTasks);
    }


    public async UniTask PlayScoreCollectionSequenceAsync(List<GridMatch> matches)
    {
        const float delayPerTask = 0.35f;

        var tasks = new List<UniTask>();
        var delay = 0f;
        foreach (var match in matches)
        {
            foreach (var cell in match.Cells)
            {
                var cellView = _cellViewsArr[cell.x, cell.y];

                if (cellView.IsOccupied)
                {
                    delay += delayPerTask;
                    var task = DelayedUniTask.Await(delay,
                        () => cellView.Token.PlayDeathSequenceAsync(_psTokenDestroy));
                    tasks.Add(task);
                }
            }
        }

        await UniTask.WhenAll(tasks);

        await PlayAltarSequenceAsync();
    }

    private async UniTask PlayAltarSequenceAsync()
    {
        var sequence = DOTween.Sequence()
            .Append(DOVirtual.Float(0, 1, 1f, _altarView.BlendState))
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(true)))
            .AppendInterval(1f)
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(false)))
            .Append(DOVirtual.Float(1, 0, 1f, _altarView.BlendState));

        await sequence.AsyncWaitForCompletion().AsUniTask();
    }

    private void OnCellViewTriggered(GridCellView view) { CellViewTriggered?.Invoke(view); }

    private void OnTapButtonClicked() { Tapped?.Invoke(); }

    #if UNITY_EDITOR
    [ContextMenu("Rebuild")]
    private void Editor_Rebuild()
    {
        _cellViews.Clear();

        foreach (var slotView in _cellsContainer.GetComponentsInChildren<GridCellView>(true))
        {
            _cellViews.Add(slotView);
        }

        EditorUtility.SetDirty(this);
    }
    #endif
}
}