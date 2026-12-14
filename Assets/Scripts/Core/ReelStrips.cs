using System.Collections.Generic;

namespace JackpotSlot.Core
{
    /// <summary>
    /// The three virtual reel strips.
    ///
    /// Each reel is a ring of 32 positions. A spin picks one stop index per reel and
    /// the player sees the three symbols that start there, wrapping around the end of
    /// the ring. The strips are written as a 16-symbol block repeated twice, which
    /// keeps the source readable while the symbol counts per reel still set the hit
    /// frequency and the return.
    ///
    /// Counts per reel: BAR / BELL / CHERRY / SEVEN
    ///   reel 1: 14 / 8 / 6 / 4
    ///   reel 2: 12 / 8 / 8 / 4
    ///   reel 3: 12 / 8 / 8 / 4
    /// No two neighbouring positions hold the same symbol, so a column never shows
    /// the same symbol twice in a row from a single stop.
    /// </summary>
    public static class ReelStrips
    {
        public const int ReelCount = 3;
        public const int VisibleRows = 3;

        private static readonly SymbolType[] ReelOneBlock =
        {
            SymbolType.Bar, SymbolType.Bell, SymbolType.Bar, SymbolType.Cherry,
            SymbolType.Bar, SymbolType.Seven, SymbolType.Bar, SymbolType.Bell,
            SymbolType.Bar, SymbolType.Cherry, SymbolType.Bar, SymbolType.Bell,
            SymbolType.Bar, SymbolType.Seven, SymbolType.Bell, SymbolType.Cherry
        };

        private static readonly SymbolType[] ReelTwoBlock =
        {
            SymbolType.Bar, SymbolType.Bell, SymbolType.Cherry, SymbolType.Bar,
            SymbolType.Seven, SymbolType.Bell, SymbolType.Bar, SymbolType.Cherry,
            SymbolType.Bar, SymbolType.Bell, SymbolType.Bar, SymbolType.Seven,
            SymbolType.Bell, SymbolType.Cherry, SymbolType.Bar, SymbolType.Cherry
        };

        private static readonly SymbolType[] ReelThreeBlock =
        {
            SymbolType.Cherry, SymbolType.Bar, SymbolType.Bell, SymbolType.Bar,
            SymbolType.Cherry, SymbolType.Seven, SymbolType.Bar, SymbolType.Bell,
            SymbolType.Bar, SymbolType.Cherry, SymbolType.Bar, SymbolType.Bell,
            SymbolType.Bar, SymbolType.Seven, SymbolType.Cherry, SymbolType.Bell
        };

        private static readonly SymbolType[][] Strips =
        {
            Repeat(ReelOneBlock),
            Repeat(ReelTwoBlock),
            Repeat(ReelThreeBlock)
        };

        /// <summary>Number of stop positions on a reel.</summary>
        public static int Length => Strips[0].Length;

        public static IReadOnlyList<SymbolType> ForReel(int reelIndex)
        {
            return Strips[reelIndex];
        }

        /// <summary>The symbol at a strip position, wrapping around the ring.</summary>
        public static SymbolType SymbolAt(int reelIndex, int stripIndex)
        {
            return Strips[reelIndex][Wrap(stripIndex)];
        }

        public static int Wrap(int stripIndex)
        {
            int length = Length;
            int wrapped = stripIndex % length;
            return wrapped < 0 ? wrapped + length : wrapped;
        }

        private static SymbolType[] Repeat(SymbolType[] block)
        {
            var strip = new SymbolType[block.Length * 2];
            for (int i = 0; i < strip.Length; i++)
            {
                strip[i] = block[i % block.Length];
            }

            return strip;
        }
    }
}
