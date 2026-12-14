using System.Collections.Generic;

namespace JackpotSlot.Core
{
    /// <summary>
    /// Works out which lines paid. Pure logic: it takes the 3x3 window and the bet and
    /// returns the wins, with no knowledge of Unity or of the presentation.
    /// </summary>
    public static class PaylineEvaluator
    {
        public static IReadOnlyList<LineWin> Evaluate(SymbolType[,] grid, int bet)
        {
            var wins = new List<LineWin>(Paylines.All.Count);

            for (int lineIndex = 0; lineIndex < Paylines.All.Count; lineIndex++)
            {
                Payline payline = Paylines.All[lineIndex];
                SymbolType first = grid[0, payline.RowIndex];
                bool threeOfAKind = true;

                for (int reel = 1; reel < ReelStrips.ReelCount; reel++)
                {
                    if (grid[reel, payline.RowIndex] != first)
                    {
                        threeOfAKind = false;
                        break;
                    }
                }

                if (!threeOfAKind)
                {
                    continue;
                }

                SymbolDefinition symbol = SymbolCatalog.Get(first);
                wins.Add(new LineWin(payline, first, symbol.LineMultiplier, symbol.LineMultiplier * bet));
            }

            return wins;
        }
    }
}
