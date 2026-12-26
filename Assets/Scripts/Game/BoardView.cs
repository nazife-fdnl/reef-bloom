using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ReefBloom.Core;
using UnityEngine;
using UnityEngine.UI;

namespace ReefBloom.Game
{
    /// <summary>Draws the board and plays moves. Item views are pooled instead of being destroyed.</summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const float PopDuration = 0.14f;
        private const float FallDuration = 0.34f;
        private const int PiecesPerItem = 5;
        private const float AreaWidth = 1000f;
        private const float AreaHeight = 1240f;

        private readonly Dictionary<BoardItem, ItemView> _active = new Dictionary<BoardItem, ItemView>();
        private readonly Stack<ItemView> _pool = new Stack<ItemView>();

        private SpriteLibrary _sprites;
        private EffectsView _effects;
        private RectTransform _area;
        private IReadOnlyBoard _board;
        private float _cellSize;

        public event Action<GridPosition> ItemTapped;

        public static BoardView Create(Transform parent, SpriteLibrary sprites)
        {
            var image = UiFactory.CreateImage("Board", parent, sprites.Panel, Palette.Board);
            image.type = Image.Type.Sliced;
            image.gameObject.AddComponent<RectMask2D>();

            var view = image.gameObject.AddComponent<BoardView>();
            view._sprites = sprites;
            view._area = image.rectTransform;
            view._area.anchoredPosition = new Vector2(0f, -110f);
            view._effects = EffectsView.Create(parent, sprites, view._area.anchoredPosition);
            return view;
        }

        public void Show(IReadOnlyBoard board)
        {
            StopAllCoroutines();
            foreach (var view in _active.Values) Release(view);
            _active.Clear();

            _board = board;
            _cellSize = Mathf.Min(AreaWidth / board.Width, AreaHeight / board.Height);
            _area.sizeDelta = new Vector2(board.Width, board.Height) * _cellSize;

            foreach (var cell in board.AllPositions()) Spawn(board[cell], ToLocal(cell));
        }

        /// <summary>Plays a finished move: pop, then fall and refill, then a shuffle if there was one.</summary>
        public IEnumerator Play(MoveResult result)
        {
            foreach (var item in result.Damaged) _active[item].Refresh(_sprites);

            foreach (var item in result.Destroyed) _effects.Burst(_active[item].Position, Palette.Of(item), PiecesPerItem);

            var popped = result.Destroyed.Select(item => _active[item]).ToList();
            yield return Tween.Animate(PopDuration, t =>
            {
                foreach (var view in popped) view.SetScale(1f - t);
            });

            foreach (var item in result.Destroyed)
            {
                Release(_active[item]);
                _active.Remove(item);
            }

            yield return MoveItemsToCells(result);
        }

        public void ShakeItem(GridPosition position)
        {
            if (_active.TryGetValue(_board[position], out var view)) StartCoroutine(Shake(view));
        }

        /// <summary>Moves every view to the cell its item has in the board, creating the missing views.</summary>
        private IEnumerator MoveItemsToCells(MoveResult result)
        {
            RemoveViewsWithoutItem();

            var moves = new List<(ItemView view, Vector2 from, Vector2 to)>();
            for (int column = 0; column < _board.Width; column++)
            {
                int spawned = 0;
                for (int row = 0; row < _board.Height; row++)
                {
                    var cell = new GridPosition(column, row);
                    var item = _board[cell];
                    var target = ToLocal(cell);

                    if (!_active.TryGetValue(item, out var view))
                    {
                        // The booster appears where it was earned; new corals enter from above the board.
                        var start = item == result.CreatedBooster
                            ? target
                            : ToLocal(new GridPosition(column, _board.Height + spawned++));
                        view = Spawn(item, start);
                    }

                    var from = view.Position;
                    if (from != target) moves.Add((view, from, target));
                }
            }

            yield return Tween.Animate(FallDuration, t =>
            {
                float eased = Tween.EaseOutBack(t);
                foreach (var (view, from, to) in moves) view.Position = Vector2.LerpUnclamped(from, to, eased);
                if (result.CreatedBooster != null) _active[result.CreatedBooster].SetScale(eased);
            });
        }

        private void RemoveViewsWithoutItem()
        {
            var onBoard = new HashSet<BoardItem>(_board.AllPositions().Select(p => _board[p]));
            foreach (var item in _active.Keys.Where(i => !onBoard.Contains(i)).ToList())
            {
                Release(_active[item]);
                _active.Remove(item);
            }
        }

        private ItemView Spawn(BoardItem item, Vector2 position)
        {
            var view = _pool.Count > 0 ? _pool.Pop() : ItemView.Create(_area, OnItemClicked);
            view.Bind(item, _sprites, _cellSize);
            view.Position = position;
            _active.Add(item, view);
            return view;
        }

        private void Release(ItemView view)
        {
            view.gameObject.SetActive(false);
            _pool.Push(view);
        }

        private void OnItemClicked(BoardItem item)
        {
            foreach (var cell in _board.AllPositions())
            {
                if (_board[cell] != item) continue;
                ItemTapped?.Invoke(cell);
                return;
            }
        }

        private Vector2 ToLocal(GridPosition cell) => new Vector2(
            (cell.Column - (_board.Width - 1) * 0.5f) * _cellSize,
            (cell.Row - (_board.Height - 1) * 0.5f) * _cellSize);

        private static IEnumerator Shake(ItemView view)
        {
            yield return Tween.Animate(0.2f, t => view.SetRotation(Mathf.Sin(t * Mathf.PI * 4f) * 10f * (1f - t)));
        }
    }
}
