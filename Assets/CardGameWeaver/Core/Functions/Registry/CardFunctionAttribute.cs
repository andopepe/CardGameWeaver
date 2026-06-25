using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Attribute placed on CardFunctionStep classes so they can be discovered
    /// by the CardFunctionRegistry.
    /// 
    /// This allows users to create custom function steps without editing
    /// central framework lists.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false)]
    public sealed class CardFunctionAttribute : Attribute
    {
        public string FunctionId { get; }
        public string DisplayName { get; }
        public CardFunctionCategory Category { get; }
        public string Description { get; }

        public CardFunctionAttribute(
            string functionId,
            string displayName,
            CardFunctionCategory category,
            string description = "")
        {
            FunctionId = functionId;
            DisplayName = displayName;
            Category = category;
            Description = description;
        }
    }
}