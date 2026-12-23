using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    /// <summary>Common behaviour of boosters. Subclasses only describe the shape of their blast.</summary>
    public abstract class BoosterItem : BoardItem
    {
        protected BoosterItem(int id) : base(id) { }

        public sealed override bool ActivatesWhenHit => true;

        public sealed override IReadOnlyCollection<GridPosition> GetAffectedCells(IReadOnlyBoard board, GridPosition origin)
        {
            var cells = new HashSet<GridPosition>();
            foreach (var cell in board.AllPositions())
                if (IsInBlast(origin, cell))
                    cells.Add(cell);
            return cells;
        }

        protected abstract bool IsInBlast(GridPosition origin, GridPosition cell);
    }

    /// <summary>Clears a whole row or a whole column.</summary>
    public sealed class CurrentItem : BoosterItem
    {
        public bool IsHorizontal { get; }

        public CurrentItem(int id, bool isHorizontal) : base(id) => IsHorizontal = isHorizontal;

        protected override bool IsInBlast(GridPosition origin, GridPosition cell) =>
            IsHorizontal ? cell.Row == origin.Row : cell.Column == origin.Column;
    }

    /// <summary>Clears the square around itself.</summary>
    public sealed class BubbleItem : BoosterItem
    {
        public const int Radius = 1;

        public BubbleItem(int id) : base(id) { }

        protected override bool IsInBlast(GridPosition origin, GridPosition cell) =>
            System.Math.Abs(cell.Column - origin.Column) <= Radius &&
            System.Math.Abs(cell.Row - origin.Row) <= Radius;
    }
}
