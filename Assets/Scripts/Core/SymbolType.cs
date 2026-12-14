namespace JackpotSlot.Core
{
    /// <summary>
    /// Every symbol that can stop on a reel. The order matters: the value is used
    /// as an index into sprite arrays, so keep <see cref="SymbolCatalog"/> in step.
    /// </summary>
    public enum SymbolType
    {
        Bar = 0,
        Bell = 1,
        Cherry = 2,
        Seven = 3
    }
}
