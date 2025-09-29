using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using VContainer;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Ritualfall
{
public class SessionView : ScreenView
{
    public event Action<GridCellView> CellViewTriggered;

    [SerializeField]
    private Transform _cameraWaypoint;

    [SerializeField]
    private CanvasGroup _canvasGroup;

    [SerializeField]
    private TMP_Text _tmpScore;

    [SerializeField]
    private AltarView _altarView;

    [SerializeField]
    private ParticleSystem _psTokenDestroy;

    [SerializeField]
    private Transform _cellsContainer;

    [SerializeField]
    private List<GridCellView> _cellViews;

    [Inject]
    private CameraManager _cameraManager;

    private int _gridSize;
    private GridCellView[,] _cellViewsArr;

    private void Start()
    {
        _canvasGroup.alpha = 0f;
        _canvasGroup.interactable = false;

        foreach (var view in _cellViews)
        {
            view.Triggered += OnCellViewTriggered;
        }
    }

    private void OnDestroy()
    {
        foreach (var view in _cellViews)
        {
            view.Triggered -= OnCellViewTriggered;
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


    public async UniTask PlayScoreCollectionSequenceAsync(List<GridMatch> matchLines)
    {
        var tasks = (from matchLine in matchLines
            from cell in matchLine.Cells
            select _cellViewsArr[cell.x, cell.y]
            into cellView
            where cellView.IsOccupied
            select cellView.Token.PlayDeathSequenceAsync(_psTokenDestroy)).ToList();

        var sequence = DOTween.Sequence()
            .Append(DOVirtual.Float(0, 1, 1f, _altarView.BlendState))
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(true)))
            .AppendInterval(1f)
            .Append(DOVirtual.DelayedCall(0f, () => _altarView.ToggleParticles(false)))
            .Append(DOVirtual.Float(1, 0, 1f, _altarView.BlendState));

        tasks.Add(sequence.AsyncWaitForCompletion().AsUniTask());

        await UniTask.WhenAll(tasks);
    }

    private void OnCellViewTriggered(GridCellView view) { CellViewTriggered?.Invoke(view); }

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