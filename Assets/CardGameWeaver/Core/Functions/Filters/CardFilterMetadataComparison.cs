using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// One metadata comparison inside a CardFilter.
    /// </summary>
    [Serializable]
    public class CardFilterMetadataComparison
    {
        /// <summary>
        /// Metadata key to check on the card definition.
        /// Examples: coreValue, cost, attack, health, rank, suit.
        /// </summary>
        public string MetadataKey;

        /// <summary>
        /// Type of comparison to perform.
        /// </summary>
        public CardMetadataComparisonType ComparisonType = CardMetadataComparisonType.Equal;

        /// <summary>
        /// Value to compare against.
        /// This can be a constant, named variable, previous result, card metadata,
        /// player variable, or game variable.
        /// </summary>
        public ValueSource CompareValue = ValueSource.Constant(0);

        /// <summary>
        /// Returns authoring validation messages for this metadata comparison.
        /// These messages are used by card validation and editor UI.
        /// </summary>
        public List<string> ValidateComparison()
        {
            List<string> messages = new();

            if (string.IsNullOrWhiteSpace(MetadataKey))
                messages.Add("Metadata comparison has an empty metadata key.");

            if (ComparisonType != CardMetadataComparisonType.Exists &&
                ComparisonType != CardMetadataComparisonType.DoesNotExist &&
                CompareValue == null)
            {
                messages.Add("Metadata comparison needs a compare value.");
            }

            return messages;
        }
    }
}