namespace JackpotSlot.Core
{
    /// <summary>
    /// Everything the game needs to know about one symbol: how it is named, which
    /// sprite draws it, and what three of it pay on a payline.
    /// </summary>
    public sealed class SymbolDefinition
    {
        public SymbolDefinition(SymbolType type, string displayName, string artResourcePath, int lineMultiplier)
        {
            Type = type;
            DisplayName = displayName;
            ArtResourcePath = artResourcePath;
            LineMultiplier = lineMultiplier;
        }

        public SymbolType Type { get; }

        public string DisplayName { get; }

        /// <summary>Path under a Resources folder, without the extension.</summary>
        public string ArtResourcePath { get; }

        /// <summary>Payout for three of this symbol on one payline, as a multiple of the bet.</summary>
        public int LineMultiplier { get; }
    }
}
