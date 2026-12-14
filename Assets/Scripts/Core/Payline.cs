using System.Collections.Generic;

namespace JackpotSlot.Core
{
    /// <summary>One horizontal line across the three reels.</summary>
    public sealed class Payline
    {
        public Payline(string name, int rowIndex)
        {
            Name = name;
            RowIndex = rowIndex;
        }

        public string Name { get; }

        /// <summary>Visible row this line runs along: 0 is the top row, 2 the bottom.</summary>
        public int RowIndex { get; }
    }

    /// <summary>
    /// The lines the game pays on. All three visible rows pay, which is the simplest
    /// rule that still matches the brief: three matching symbols across the window.
    /// </summary>
    public static class Paylines
    {
        public const int MiddleRow = 1;

        public static readonly IReadOnlyList<Payline> All = new[]
        {
            new Payline("Top", 0),
            new Payline("Middle", MiddleRow),
            new Payline("Bottom", 2)
        };
    }
}
