using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Reusable card matching rules.
    /// 
    /// CardFilter is intentionally separate from any one function step.
    /// This allows many future steps to reuse the same filtering system.
    /// </summary>
    [Serializable]
    public class CardFilter
    {
        /// <summary>
        /// Zones to search.
        /// If this list is empty, the filter has no zones to search.
        /// </summary>
        public List<ZoneReference> Zones = new();

        /// <summary>
        /// If set, the card definition must have this tag.
        /// Tags are matched case insensitively through CardDefinition.HasTag.
        /// </summary>
        public string HasTag;

        /// <summary>
        /// If this list has entries, the card definition must have at least one of them.
        /// </summary>
        public List<string> HasAnyTag = new();

        /// <summary>
        /// If this list has entries, the card definition must have every tag in the list.
        /// </summary>
        public List<string> HasAllTags = new();

        /// <summary>
        /// If this list has entries, the card definition must not have any of these tags.
        /// </summary>
        public List<string> DoesNotHaveTags = new();

        /// <summary>
        /// If true, face down cards do not match.
        /// </summary>
        public bool FaceUpOnly;

        /// <summary>
        /// Owner filter.
        /// </summary>
        public CardPlayerFilterMode OwnerFilterMode = CardPlayerFilterMode.Any;

        /// <summary>
        /// Used when OwnerFilterMode is SpecificPlayer.
        /// </summary>
        public int OwnerPlayerId;

        /// <summary>
        /// Controller filter.
        /// </summary>
        public CardPlayerFilterMode ControllerFilterMode = CardPlayerFilterMode.Any;

        /// <summary>
        /// Used when ControllerFilterMode is SpecificPlayer.
        /// </summary>
        public int ControllerPlayerId;

        /// <summary>
        /// Metadata comparisons that must all pass.
        /// </summary>
        public List<CardFilterMetadataComparison> MetadataComparisons = new();

        /// <summary>
        /// Returns authoring validation messages for this filter.
        /// These messages are used by card validation and editor UI.
        /// </summary>
        public List<string> ValidateFilter()
        {
            List<string> messages = new();

            if (Zones == null || Zones.Count == 0)
                messages.Add("CardFilter has no search zones, so it will not find any cards.");

            if (!HasAnyCriteria())
                messages.Add("CardFilter has no criteria, so it will match every card in its search zones.");

            if (MetadataComparisons != null)
            {
                for (int i = 0; i < MetadataComparisons.Count; i++)
                {
                    CardFilterMetadataComparison comparison = MetadataComparisons[i];

                    if (comparison == null)
                    {
                        messages.Add($"Metadata comparison {i} is null.");
                        continue;
                    }

                    foreach (string comparisonMessage in comparison.ValidateComparison())
                        messages.Add($"Metadata comparison {i}: {comparisonMessage}");
                }
            }

            return messages;
        }

        /// <summary>
        /// Returns true if the filter has at least one active matching rule.
        /// Search zones are not counted as criteria.
        /// </summary>
        public bool HasAnyCriteria()
        {
            if (!string.IsNullOrWhiteSpace(HasTag))
                return true;

            if (StringListHasUsableEntry(HasAnyTag))
                return true;

            if (StringListHasUsableEntry(HasAllTags))
                return true;

            if (StringListHasUsableEntry(DoesNotHaveTags))
                return true;

            if (FaceUpOnly)
                return true;

            if (OwnerFilterMode != CardPlayerFilterMode.Any)
                return true;

            if (ControllerFilterMode != CardPlayerFilterMode.Any)
                return true;

            if (MetadataComparisons != null && MetadataComparisons.Count > 0)
                return true;

            return false;
        }

        private static bool StringListHasUsableEntry(List<string> values)
        {
            if (values == null)
                return false;

            foreach (string value in values)
            {
                if (!string.IsNullOrWhiteSpace(value))
                    return true;
            }

            return false;
        }
    }
}