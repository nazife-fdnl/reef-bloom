using System;
using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    /// <summary>Read-only view of the board. Items and the UI only ever see this.</summary>
    public interface IReadOnlyBoard
    {
        int Width { get; }
        int Height { get; }
        BoardItem this[GridPosition position] { get; }
        bool Contains(GridPosition position);
        IEnumerable<GridPosition> AllPositions();
    }

    /// <summary>Stores items in a grid. It knows nothing about game rules.</summary>
    public sealed class Board : IReadOnlyBoard
    {
        private readonly BoardItem[,] _cells;

        public int Width { get; }
        public int Height { get; }

        public Board(int width, int height)
        {
            if (width <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            if (height <= 0) throw new ArgumentOutOfRangeException(nameof(height));

            Width = width;
            Height = height;
            _cells = new BoardItem[width, height];
        }

        public BoardItem this[GridPosition position]
        {
            get => _cells[position.Column, position.Row];
            set => _cells[position.Column, position.Row] = value;
        }

        public bool Contains(GridPosition position) =>
            position.Column >= 0 && position.Column < Width &&
            position.Row >= 0 && position.Row < Height;

        public IEnumerable<GridPosition> AllPositions()
        {
            for (int row = 0; row < Height; row++)
                for (int column = 0; column < Width; column++)
                    yield return new GridPosition(column, row);
        }
    }
}
