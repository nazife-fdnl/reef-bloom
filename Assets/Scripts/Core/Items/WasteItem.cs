using System;

namespace MercanBahcesi.Core
{
    /// <summary>Obstacle. It can't be tapped; it is cleaned by blasts next to it or on it.</summary>
    public sealed class WasteItem : BoardItem
    {
        public int Health { get; private set; }

        public WasteItem(int id, int health) : base(id)
        {
            if (health <= 0) throw new ArgumentOutOfRangeException(nameof(health));
            Health = health;
        }

        public override bool IsHitByNeighbours => true;

        public override bool TakeHit()
        {
            Health--;
            return Health <= 0;
        }
    }
}
