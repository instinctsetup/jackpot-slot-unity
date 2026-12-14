using System;

namespace JackpotSlot.Core
{
    /// <summary>
    /// The game rules and the wallet: how much the player has, what the next spin
    /// costs, and what it pays. It never touches the screen; the view asks it for a
    /// result and then animates the reels to match.
    /// </summary>
    public sealed class SlotMachineEngine
    {
        public const int DefaultStartingCredits = 500;

        /// <summary>Bets the player can choose between, in credits.</summary>
        public static readonly int[] BetLevels = { 10, 50, 100 };

        private readonly IRandomSource _random;
        private readonly int[] _stopIndices = new int[ReelStrips.ReelCount];
        private readonly SymbolType[,] _grid = new SymbolType[ReelStrips.ReelCount, ReelStrips.VisibleRows];

        public SlotMachineEngine(IRandomSource random, int startingCredits = DefaultStartingCredits)
        {
            _random = random ?? throw new ArgumentNullException(nameof(random));
            Credits = startingCredits;
            Bet = BetLevels[0];
        }

        public int Credits { get; private set; }

        public int Bet { get; private set; }

        public bool CanAffordSpin => Credits >= Bet;

        /// <summary>Changes the bet if the amount is one of the allowed levels.</summary>
        public bool TrySetBet(int bet)
        {
            for (int i = 0; i < BetLevels.Length; i++)
            {
                if (BetLevels[i] == bet)
                {
                    Bet = bet;
                    return true;
                }
            }

            return false;
        }

        public void AddCredits(int amount)
        {
            if (amount > 0)
            {
                Credits += amount;
            }
        }

        /// <summary>
        /// Takes the bet, draws a stop for each reel, works out the window and pays any
        /// winning lines. Returns null when the player cannot cover the bet.
        /// </summary>
        public SpinResult Spin()
        {
            if (!CanAffordSpin)
            {
                return null;
            }

            Credits -= Bet;

            for (int reel = 0; reel < ReelStrips.ReelCount; reel++)
            {
                int stop = _random.NextIndex(ReelStrips.Length);
                _stopIndices[reel] = stop;

                for (int row = 0; row < ReelStrips.VisibleRows; row++)
                {
                    _grid[reel, row] = ReelStrips.SymbolAt(reel, stop + row);
                }
            }

            var wins = PaylineEvaluator.Evaluate(_grid, Bet);

            int payout = 0;
            for (int i = 0; i < wins.Count; i++)
            {
                payout += wins[i].Amount;
            }

            Credits += payout;

            return new SpinResult(_stopIndices, _grid, wins, Bet, payout);
        }
    }
}
