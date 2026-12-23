using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    public enum CoralColor { Red, Yellow, Green, Blue, Purple }

    /// <summary>Normal piece. Tapping it collects the connected group of the same colour.</summary>
    public sealed class CoralItem : BoardItem
    {
        public const int MinimumGroupSize = 2;

        public CoralColor Color { get; }

        public CoralItem(int id, CoralColor color) : base(id) => Color = color;

        public override bool EarnsBooster => true;
        public override bool HitsNeighbours => true;

        /// <summary>Finds the connected group with a breadth-first search.</summary>
        public override IReadOnlyCollection<GridPosition> GetAffectedCells(IReadOnlyBoard board, GridPosition origin)
        {
            var group = new HashSet<GridPosition> { origin };
            var queue = new Queue<GridPosition>();
            queue.Enqueue(origin);

            while (queue.Count > 0)
            {
                foreach (var neighbour in queue.Dequeue().Neighbours())
                {
                    if (board.Contains(neighbour) &&
                        board[neighbour] is CoralItem coral && coral.Color == Color &&
                        group.Add(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }

            return group.Count >= MinimumGroupSize ? group : NoCells;
        }
    }
}
