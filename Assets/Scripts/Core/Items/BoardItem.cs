using System;
using System.Collections.Generic;

namespace MercanBahcesi.Core
{
    /// <summary>
    /// Base class of everything that can sit in a cell. The engine only talks to this type,
    /// so a new item is added by writing a new subclass, without touching the engine.
    /// </summary>
    public abstract class BoardItem
    {
        protected static readonly IReadOnlyCollection<GridPosition> NoCells = Array.Empty<GridPosition>();

        public int Id { get; }

        protected BoardItem(int id) => Id = id;

        /// <summary>Cells that are hit when this item is activated. Empty means it can't be tapped.</summary>
        public virtual IReadOnlyCollection<GridPosition> GetAffectedCells(IReadOnlyBoard board, GridPosition origin) => NoCells;

        /// <summary>True if a tap on this item can create a booster.</summary>
        public virtual bool EarnsBooster => false;

        /// <summary>True if this item is activated when another blast reaches it.</summary>
        public virtual bool ActivatesWhenHit => false;

        /// <summary>True if activating this item also hits fragile neighbours, such as waste.</summary>
        public virtual bool HitsNeighbours => false;

        /// <summary>True if a blast in a neighbouring cell also hits this item.</summary>
        public virtual bool IsHitByNeighbours => false;

        /// <summary>Applies one hit. Returns true if the item is destroyed.</summary>
        public virtual bool TakeHit() => true;
    }
}
