namespace JackpotSlot.Core
{
    /// <summary>
    /// Source of randomness for the reels. Kept behind an interface so the game can be
    /// run headless with a fixed seed in tests, and swapped for a different generator
    /// later without touching the engine.
    /// </summary>
    public interface IRandomSource
    {
        /// <summary>Uniform integer in [0, exclusiveUpperBound).</summary>
        int NextIndex(int exclusiveUpperBound);
    }
}
