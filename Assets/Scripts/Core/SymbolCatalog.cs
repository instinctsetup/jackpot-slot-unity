using System.Collections.Generic;

namespace JackpotSlot.Core
{
    /// <summary>
    /// The four symbols and their payouts. Multipliers are applied to the bet, so a
    /// 10G bet with three sevens pays 280G. These numbers are what the return to
    /// player in the README is calculated from.
    /// </summary>
    public static class SymbolCatalog
    {
        private static readonly SymbolDefinition[] Definitions =
        {
            new SymbolDefinition(SymbolType.Bar, "BAR", "Art/slot-symbol4", 2),
            new SymbolDefinition(SymbolType.Bell, "BELL", "Art/slot-symbol3", 4),
            new SymbolDefinition(SymbolType.Cherry, "CHERRY", "Art/slot-symbol2", 7),
            new SymbolDefinition(SymbolType.Seven, "SEVEN", "Art/slot-symbol1", 28)
        };

        private static readonly Dictionary<SymbolType, SymbolDefinition> ByType = BuildLookup();

        public static IReadOnlyList<SymbolDefinition> All => Definitions;

        public static SymbolDefinition Get(SymbolType type)
        {
            return ByType[type];
        }

        private static Dictionary<SymbolType, SymbolDefinition> BuildLookup()
        {
            var lookup = new Dictionary<SymbolType, SymbolDefinition>(Definitions.Length);
            foreach (SymbolDefinition definition in Definitions)
            {
                lookup.Add(definition.Type, definition);
            }

            return lookup;
        }
    }
}
