using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    /// <summary>
    /// What happened in one move, in the order the player should see it.
    /// The view plays it back, so the rules never wait for an animation.
    /// </summary>
    public sealed class MoveResult
    {
        public List<BoardItem> Destroyed { get; } = new List<BoardItem>();
        public List<BoardItem> Damaged { get; } = new List<BoardItem>();
        public BoardItem CreatedBooster { get; internal set; }
        public bool WasShuffled { get; internal set; }
    }
}
