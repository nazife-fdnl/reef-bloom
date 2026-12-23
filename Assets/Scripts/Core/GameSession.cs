using System;
using System.Collections.Generic;
using System.Linq;

namespace MercanBahcesi.Core
{
    public enum GameState { Playing, Won, Lost }

    /// <summary>One attempt at a level: counts moves, follows goals and decides the result.</summary>
    public sealed class GameSession
    {
        private readonly BoardEngine _engine;
        private readonly List<Goal> _goals;

        public int MovesLeft { get; private set; }
        public GameState State { get; private set; } = GameState.Playing;
        public IReadOnlyBoard Board => _engine.Board;
        public IReadOnlyList<Goal> Goals => _goals;

        /// <summary>Raised after every valid move, when moves, goals and state are up to date.</summary>
        public event Action<MoveResult> MovePlayed;

        public GameSession(LevelData level, IRandom random)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));

            var factory = new ItemFactory(random, level.colors);
            _engine = new BoardEngine(level.CreateBoard(factory), factory, random);
            _goals = level.CreateGoals();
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
