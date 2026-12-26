using System;

namespace ReefBloom.Core
{
    /// <summary>Something the player must collect. Subclasses decide which items count.</summary>
    public abstract class Goal
    {
        public int Amount { get; }
        public int Remaining { get; private set; }
        public bool IsComplete => Remaining == 0;

        protected Goal(int amount)
        {
            if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
            Amount = amount;
            Remaining = amount;
        }

        public abstract bool Counts(BoardItem item);

        public void Register(BoardItem destroyed)
        {
            if (!IsComplete && Counts(destroyed)) Remaining--;
        }
    }

    public sealed class CollectCoralGoal : Goal
    {
        public CoralColor Color { get; }

        public CollectCoralGoal(CoralColor color, int amount) : base(amount) => Color = color;

        public override bool Counts(BoardItem item) => item is CoralItem coral && coral.Color == Color;
    }

    public sealed class CleanWasteGoal : Goal
    {
        public CleanWasteGoal(int amount) : base(amount) { }

        public override bool Counts(BoardItem item) => item is WasteItem;
    }
}
