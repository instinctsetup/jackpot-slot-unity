using System.Collections.Generic;

namespace JackpotSlot.Core
{
    /// <summary>
    /// The outcome of one spin: where each reel stopped, the 3x3 window the player
    /// sees, the lines that paid and the total paid out.
    /// </summary>
    public sealed class SpinResult
    {
        private readonly SymbolType[,] _grid;

        public SpinResult(int[] stopIndices, SymbolType[,] grid, IReadOnlyList<LineWin> wins, int bet, int totalPayout)
        {
            StopIndices = (int[])stopIndices.Clone();
            _grid = (SymbolType[,])grid.Clone();
            Wins = wins;
            Bet = bet;
            TotalPayout = totalPayout;
        }

        /// <summary>Stop index chosen on each reel, in reel order.</summary>
        public int[] StopIndices { get; }

        /// <summary>Lines that paid, top to bottom.</summary>
        public IReadOnlyList<LineWin> Wins { get; }

        public int Bet { get; }

        public int TotalPayout { get; }

        public bool IsWin => TotalPayout > 0;

        /// <summary>Three sevens on the middle line, the game's jackpot.</summary>
        public bool IsJackpot
        {
            get
            {
                for (int i = 0; i < Wins.Count; i++)
                {
                    LineWin win = Wins[i];
                    if (win.Symbol == SymbolType.Seven && win.Line.RowIndex == Paylines.MiddleRow)
                    {
                        return true;
                    }
                }

                return false;
            }
        }

        /// <summary>Symbol shown at a reel and visible row.</summary>
        public SymbolType GetSymbol(int reelIndex, int rowIndex)
        {
            return _grid[reelIndex, rowIndex];
        }
    }
}
