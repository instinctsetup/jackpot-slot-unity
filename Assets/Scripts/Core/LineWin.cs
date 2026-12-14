namespace JackpotSlot.Core
{
    /// <summary>A single paying line in a spin: three of a kind across the reels.</summary>
    public sealed class LineWin
    {
        public LineWin(Payline line, SymbolType symbol, int multiplier, int amount)
        {
            Line = line;
            Symbol = symbol;
            Multiplier = multiplier;
            Amount = amount;
        }

        public Payline Line { get; }

        public SymbolType Symbol { get; }

        /// <summary>Payout multiple of the bet for this line.</summary>
        public int Multiplier { get; }

        /// <summary>Credits this line pays.</summary>
        public int Amount { get; }
    }
}
