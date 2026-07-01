namespace CardGameWeaver.Core
{
    /// <summary>
    /// Supported metadata comparison operations for CardFilter.
    /// </summary>
    public enum CardMetadataComparisonType
    {
        Exists,
        DoesNotExist,

        Equal,
        NotEqual,

        GreaterThan,
        GreaterThanOrEqual,

        LessThan,
        LessThanOrEqual,

        ContainsText,
        DoesNotContainText
    }
}