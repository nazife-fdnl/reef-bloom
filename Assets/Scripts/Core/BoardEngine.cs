using System;
using System.Collections.Generic;
using System.Linq;

namespace MercanBahcesi.Core
{
    /// <summary>Applies the rules of a move: blast, booster, gravity, refill and shuffle.</summary>
    public sealed class BoardEngine
    {
        private const int MaxShuffleAttempts = 20;

        private readonly Board _board;
        private readonly ItemFactory _factory;
        private readonly IRandom _random;

        public IReadOnlyBoard Board => _board;

        public BoardEngine(Board board, ItemFactory factory, IRandom random)
        {
            _board = board ?? throw new ArgumentNullException(nameof(board));
            _factory = factory ?? throw new ArgumentNullException(nameof(factory));
            _random = random ?? throw new ArgumentNullException(nameof(random));

            Refill();
            EnsureMoveExists();
        }

        /// <summary>Plays a tap. Returns null, and changes nothing, if the tap is not a valid move.</summary>
        public MoveResult Tap(GridPosition position)
        {
            if (!_board.Contains(position)) return null;

            var tapped = _board[position];
            var cells = tapped.GetAffectedCells(_board, position);
            if (cells.Count == 0) return null;

            var result = new MoveResult();
            foreach (var cell in CollectHits(tapped, cells)) Hit(cell, result);

            if (tapped.EarnsBooster)
            {
                result.CreatedBooster = _factory.CreateBoosterFor(cells.Count);
                if (result.CreatedBooster != null) _board[position] = result.CreatedBooster;
            }

            ApplyGravity();
            Refill();
            result.WasShuffled = EnsureMoveExists();
            return result;
        }

        public bool HasMove() => _board.AllPositions().Any(p => _board[p].GetAffectedCells(_board, p).Count > 0);

        /// <summary>Expands the first blast with chain reactions and fragile neighbours. Each cell is hit once.</summary>
        private HashSet<GridPosition> CollectHits(BoardItem tapped, IReadOnlyCollection<GridPosition> firstCells)
        {
            var hits = new HashSet<GridPosition>(firstCells);
            var pending = new Queue<GridPosition>(firstCells);

            if (tapped.HitsNeighbours)
            {
                foreach (var neighbour in firstCells.SelectMany(c => c.Neighbours()))
                    if (_board.Contains(neighbour) && _board[neighbour].IsHitByNeighbours)
                        hits.Add(neighbour);
            }

            while (pending.Count > 0)
            {
                var cell = pending.Dequeue();
                if (!_board[cell].ActivatesWhenHit) continue;

                foreach (var next in _board[cell].GetAffectedCells(_board, cell))
                    if (hits.Add(next))
                        pending.Enqueue(next);
            }

            return hits;
        }

        private void Hit(GridPosition cell, MoveResult result)
        {
            var item = _board[cell];
            if (item.TakeHit())
            {
                result.Destroyed.Add(item);
                _board[cell] = null;
            }
            else
            {
                result.Damaged.Add(item);
            }
        }

        private void ApplyGravity()
        {
            for (int column = 0; column < _board.Width; column++)
            {
                int target = 0;
                for (int row = 0; row < _board.Height; row++)
                {
                    var from = new GridPosition(column, row);
                    var item = _board[from];
                    if (item == null) continue;

                    _board[from] = null;
                    _board[new GridPosition(column, target++)] = item;
                }
            }
        }

        private void Refill()
        {
            foreach (var cell in _board.AllPositions())
                if (_board[cell] == null)
                    _board[cell] = _factory.CreateRandomCoral();
        }

        /// <summary>Shuffles corals if no move is left. Returns true if the board was changed.</summary>
        private bool EnsureMoveExists()
        {
            if (HasMove()) return false;

            var cells = _board.AllPositions().Where(p => _board[p] is CoralItem).ToList();
            for (int attempt = 0; attempt < MaxShuffleAttempts; attempt++)
            {
                Shuffle(cells);
                if (HasMove()) return true;
            }

            ForceMove(cells);
            return true;
        }

        /// <summary>Fisher-Yates shuffle, so every order is equally likely.</summary>
        private void Shuffle(IReadOnlyList<GridPosition> cells)
        {
            for (int i = cells.Count - 1; i > 0; i--)
            {
                int j = _random.Next(i + 1);
                (_board[cells[i]], _board[cells[j]]) = (_board[cells[j]], _board[cells[i]]);
            }
        }

        /// <summary>Last resort: gives two neighbouring corals the same colour.</summary>
        private void ForceMove(IEnumerable<GridPosition> cells)
        {
            foreach (var cell in cells)
            {
                foreach (var neighbour in cell.Neighbours())
                {
                    if (!_board.Contains(neighbour) || !(_board[neighbour] is CoralItem)) continue;

                    var color = ((CoralItem)_board[cell]).Color;
                    _board[neighbour] = _factory.CreateCoral(color);
                    return;
                }
            }
        }
    }
}
