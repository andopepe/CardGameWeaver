namespace CardGameWeaver.Core
{
    /// <summary>
    /// Supported constant value types for ValueSource.
    /// 
    /// ValueSource avoids using object fields for Unity authored constants because
    /// Unity does not serialize object values cleanly in the Inspector.
    /// </summary>
    public enum ValueConstantType
    {
        Int,
        Float,
        String,
        Bool
    }
}