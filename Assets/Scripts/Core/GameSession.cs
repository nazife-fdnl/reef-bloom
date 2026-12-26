using System;
using System.Collections.Generic;
using System.Linq;

namespace ReefBloom.Core
{
    public enum GameState { Playing, Won, Lost }

    /// <summary>One attempt at a level: counts moves, follows goals and decides the result.</summary>
    public sealed class GameSession
    {
        private readonly BoardEngine _engine;
        private readonly List<Goal> _goals;
        private readonly int _totalMoves;

        public int MovesLeft { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;
        public IReadOnlyBoard Board => _engine.Board;
        public IReadOnlyList<Goal> Goals => _goals;

        /// <summary>How much of the goals is done, from 0 to 1.</summary>
        public float Progress => _goals.Average(g => 1f - (float)g.Remaining / g.Amount);

        /// <summary>1 to 3 for a win, by the share of moves left. 0 if the level is not won.</summary>
        public int Stars
        {
            get
            {
                if (State != GameState.Won) return 0;
                float left = (float)MovesLeft / _totalMoves;
                return left >= 0.4f ? 3 : left >= 0.2f ? 2 : 1;
            }
        }

        /// <summary>Raised after every valid move, when moves, goals and state are up to date.</summary>
        public event Action<MoveResult> MovePlayed;

        public GameSession(LevelData level, IRandom random)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));

            var factory = new ItemFactory(random, level.colors);
            _engine = new BoardEngine(level.CreateBoard(factory), factory, random);
            _goals = level.CreateGoals();
            _totalMoves = level.moves;
            MovesLeft = level.moves;
        }

        /// <summary>Returns false if the game is over or the tap is not a valid move.</summary>
        public bool Tap(GridPosition position)
        {
            if (State != GameState.Playing) return false;

            var result = _engine.Tap(position);
            if (result == null) return false;

            MovesLeft--;
            foreach (var item in result.Destroyed)
                foreach (var goal in _goals)
                    goal.Register(item);

            if (_goals.All(g => g.IsComplete)) State = GameState.Won;
            else if (MovesLeft == 0) State = GameState.Lost;

            MovePlayed?.Invoke(result);
            return true;
        }
    }
}
