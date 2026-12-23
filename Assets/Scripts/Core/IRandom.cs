using System;

namespace MercanBahcesi.Core
{
    /// <summary>Randomness behind an interface, so tests can use a fixed seed.</summary>
    public interface IRandom
    {
        /// <summary>Returns a value from 0 up to, but not including, maxExclusive.</summary>
        int Next(int maxExclusive);
    }

    public sealed class SeededRandom : IRandom
    {
        private readonly Random _random;

        public SeededRandom(int seed) => _random = new Random(seed);

        public int Next(int maxExclusive) => _random.Next(maxExclusive);
    }
}
