using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Describes one available CardFunctionStep type.
    /// 
    /// This metadata is used by the future CardGameWeaver editor window
    /// to show a searchable list of reusable function blocks.
    /// </summary>
    public class CardFunctionMetadata
    {
        /// <summary>
        /// Stable id for this function type.
        /// Example: core.effect.gain_points
        /// </summary>
        public string FunctionId { get; }

        /// <summary>
        /// Human readable name shown in editor tools.
        /// Example: Gain Points
        /// </summary>
        public string DisplayName { get; }

        /// <summary>
        /// Category used to group the function in editor UI.
        /// </summary>
        public CardFunctionCategory Category { get; }

        /// <summary>
        /// Short explanation of what the function does.
        /// </summary>
        public string Description { get; }

        /// <summary>
        /// Runtime C# type that implements this function.
        /// </summary>
        public Type StepType { get; }

        public CardFunctionMetadata(
            string functionId,
            string displayName,
            CardFunctionCategory category,
            string description,
            Type stepType)
        {
            FunctionId = functionId;
            DisplayName = displayName;
            Category = category;
            Description = description;
            StepType = stepType;
        }
    }
}