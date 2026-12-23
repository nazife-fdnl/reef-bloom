using System;

namespace MercanBahcesi.Core
{
    /// <summary>The only place where items are created and given their ids.</summary>
    public sealed class ItemFactory
    {
        public const int CurrentGroupSize = 5;
        public const int BubbleGroupSize = 7;

        private readonly IRandom _random;
        private readonly int _colorCount;
        private int _nextId = 1;

        public ItemFactory(IRandom random, int colorCount)
        {
            int available = Enum.GetValues(typeof(CoralColor)).Length;
            if (colorCount < 2 || colorCount > available) throw new ArgumentOutOfRangeException(nameof(colorCount));

            _random = random ?? throw new ArgumentNullException(nameof(random));
            _colorCount = colorCount;
        }

        public BoardItem CreateRandomCoral() => CreateCoral((CoralColor)_random.Next(_colorCount));

        public BoardItem CreateCoral(CoralColor color) => new CoralItem(_nextId++, color);

        public BoardItem CreateWaste(int health) => new WasteItem(_nextId++, health);

        /// <summary>Returns the booster earned by a group of this size, or null if it is too small.</summary>
        public BoardItem CreateBoosterFor(int groupSize)
        {
            if (groupSize >= BubbleGroupSize) return new BubbleItem(_nextId++);
            if (groupSize >= CurrentGroupSize) return new CurrentItem(_nextId++, _random.Next(2) == 0);
            return null;
        }
    }
}
