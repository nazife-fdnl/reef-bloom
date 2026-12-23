using System;

namespace MercanBahcesi.Core
{
    /// <summary>A cell on the board. Row 0 is the bottom row.</summary>
    public readonly struct GridPosition : IEquatable<GridPosition>
    {
        public int Column { get; }
        public int Row { get; }

        public GridPosition(int column, int row)
        {
            Column = column;
            Row = row;
        }

        public GridPosition Offset(int columns, int rows) => new GridPosition(Column + columns, Row + rows);

        public GridPosition[] Neighbours() => new[] { Offset(1, 0), Offset(-1, 0), Offset(0, 1), Offset(0, -1) };

        public bool Equals(GridPosition other) => Column == other.Column && Row == other.Row;
        public override bool Equals(object obj) => obj is GridPosition other && Equals(other);
        public override int GetHashCode() => (Column * 397) ^ Row;
        public override string ToString() => $"({Column}, {Row})";
    }
}
