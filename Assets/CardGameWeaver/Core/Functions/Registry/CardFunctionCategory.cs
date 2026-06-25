namespace CardGameWeaver.Core
{
    /// <summary>
    /// Broad category for a card function step.
    /// 
    /// Categories are used by editor tools, documentation, validation,
    /// and future function picker UI.
    /// </summary>
    public enum CardFunctionCategory
    {
        Query,
        Effect,
        Math,
        Condition,
        Branching,
        Targeting,
        Utility,
        Custom
    }
}