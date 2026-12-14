using System;
using System.Collections.Generic;
using JackpotSlot.Core;

namespace JackpotSlot.Tools
{
    /// <summary>
    /// Enumerates every stop combination on the three reels and reports what the game
    /// pays over all of them. With 32 positions per reel that is 32,768 outcomes, so the
    /// numbers are exact rather than sampled.
    /// </summary>
    internal static class Program
    {
        private static void Main()
        {
            var grid = new SymbolType[ReelStrips.ReelCount, ReelStrips.VisibleRows];
            var payouts = new SortedDictionary<int, int>();

            long combinations = 0;
            long totalPaid = 0;
            int winningSpins = 0;
            int biggestPayout = 0;
            int jackpots = 0;

            for (int first = 0; first < ReelStrips.Length; first++)
            {
                for (int second = 0; second < ReelStrips.Length; second++)
                {
                    for (int third = 0; third < ReelStrips.Length; third++)
                    {
                        int[] stops = { first, second, third };
                        FillGrid(grid, stops);

                        var result = new SpinResult(stops, grid, PaylineEvaluator.Evaluate(grid, 1), 1, 0);
                        int payout = 0;
                        foreach (LineWin win in result.Wins)
                        {
                            payout += win.Amount;
                        }

                        combinations++;
                        totalPaid += payout;

                        if (payout > 0)
                        {
                            winningSpins++;
                        }

                        if (payout > biggestPayout)
                        {
                            biggestPayout = payout;
                        }

                        if (result.IsJackpot)
                        {
                            jackpots++;
                        }

                        if (!payouts.ContainsKey(payout))
                        {
                            payouts[payout] = 0;
                        }

                        payouts[payout]++;
                    }
                }
            }

            Console.WriteLine("stop combinations:      " + combinations);
            Console.WriteLine("return to player:       " + ((double)totalPaid / combinations).ToString("P4"));
            Console.WriteLine("spins that pay:         " + ((double)winningSpins / combinations).ToString("P2"));
            Console.WriteLine("biggest single payout:  " + biggestPayout + "x bet");
            Console.WriteLine("jackpot frequency:      1 in " + ((double)combinations / jackpots).ToString("F0"));
            Console.WriteLine();
            Console.WriteLine("payout distribution (x bet: outcomes)");

            foreach (KeyValuePair<int, int> entry in payouts)
            {
                Console.WriteLine("  " + entry.Key.ToString().PadLeft(2) + "x : " + entry.Value);
            }
        }

        private static void FillGrid(SymbolType[,] grid, int[] stops)
        {
            for (int reel = 0; reel < ReelStrips.ReelCount; reel++)
            {
                for (int row = 0; row < ReelStrips.VisibleRows; row++)
                {
                    grid[reel, row] = ReelStrips.SymbolAt(reel, stops[reel] + row);
                }
            }
        }
    }
}
