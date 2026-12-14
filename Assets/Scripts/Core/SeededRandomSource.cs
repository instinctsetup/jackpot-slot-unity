using System;

namespace JackpotSlot.Core
{
    /// <summary>
    /// Uniform random stop indices from <see cref="System.Random"/>.
    ///
    /// Every spin asks for one index per reel, each equally likely across the strip,
    /// and nothing about the previous spin affects the next one. The seeded
    /// constructor exists so a run can be reproduced exactly while testing.
    /// </summary>
    public sealed class SeededRandomSource : IRandomSource
    {
        private readonly Random _random;

        public SeededRandomSource()
        {
            _random = new Random();
        }

        public SeededRandomSource(int seed)
        {
            _random = new Random(seed);
        }

        public int NextIndex(int exclusiveUpperBound)
        {
            if (exclusiveUpperBound <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(exclusiveUpperBound));
            }

            return _random.Next(exclusiveUpperBound);
        }
    }
}
