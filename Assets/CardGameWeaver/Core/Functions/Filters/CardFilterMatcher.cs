using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Evaluates CardFilter objects against runtime cards.
    /// </summary>
    public static class CardFilterMatcher
    {
        /// <summary>
        /// Finds all cards in the filter's zones that match the filter rules.
        /// </summary>
        public static List<CardInstance> GetMatchingCards(
            CardExecutionContext context,
            CardFilter filter)
        {
            List<CardInstance> matches = new();

            if (context == null || filter == null)
                return matches;

            HashSet<string> seenCardIds = new();

            foreach (ZoneReference zoneReference in filter.Zones)
            {
                CardZone zone = zoneReference.Resolve(context.State);

                foreach (CardInstance card in zone.Cards)
                {
                    if (card == null)
                        continue;

                    if (!seenCardIds.Add(card.InstanceId))
                        continue;

                    if (Matches(context, card, filter))
                        matches.Add(card);
                }
            }

            return matches;
        }

        /// <summary>
        /// Checks one card against one filter.
        /// </summary>
        public static bool Matches(
            CardExecutionContext context,
            CardInstance card,
            CardFilter filter)
        {
            if (context == null || card == null || filter == null)
                return false;

            CardDefinition definition = context.State.GetCardDefinition(card.DefinitionId);

            if (filter.FaceUpOnly && !card.IsFaceUp)
                return false;

            if (!MatchesPlayerFilter(
                    filter.OwnerFilterMode,
                    filter.OwnerPlayerId,
                    card.OwnerPlayerId,
                    context.ActingPlayerId))
            {
                return false;
            }

            if (!MatchesPlayerFilter(
                    filter.ControllerFilterMode,
                    filter.ControllerPlayerId,
                    card.ControllerPlayerId,
                    context.ActingPlayerId))
            {
                return false;
            }

            if (!string.IsNullOrWhiteSpace(filter.HasTag) && !definition.HasTag(filter.HasTag))
                return false;

            if (HasUsableEntries(filter.HasAnyTag))
            {
                bool hasAny = false;

                foreach (string tag in filter.HasAnyTag)
                {
                    if (string.IsNullOrWhiteSpace(tag))
                        continue;

                    if (definition.HasTag(tag))
                    {
                        hasAny = true;
                        break;
                    }
                }

                if (!hasAny)
                    return false;
            }

            if (HasUsableEntries(filter.HasAllTags))
            {
                foreach (string tag in filter.HasAllTags)
                {
                    if (string.IsNullOrWhiteSpace(tag))
                        continue;

                    if (!definition.HasTag(tag))
                        return false;
                }
            }

            if (HasUsableEntries(filter.DoesNotHaveTags))
            {
                foreach (string tag in filter.DoesNotHaveTags)
                {
                    if (string.IsNullOrWhiteSpace(tag))
                        continue;

                    if (definition.HasTag(tag))
                        return false;
                }
            }

            foreach (CardFilterMetadataComparison comparison in filter.MetadataComparisons)
            {
                if (comparison == null)
                    continue;

                if (!MatchesMetadataComparison(context, definition, comparison))
                    return false;
            }

            return true;
        }

        private static bool MatchesPlayerFilter(
            CardPlayerFilterMode mode,
            int specificPlayerId,
            int actualPlayerId,
            int actingPlayerId)
        {
            switch (mode)
            {
                case CardPlayerFilterMode.Any:
                    return true;

                case CardPlayerFilterMode.ActingPlayer:
                    return actualPlayerId == actingPlayerId;

                case CardPlayerFilterMode.SpecificPlayer:
                    return actualPlayerId == specificPlayerId;

                default:
                    return true;
            }
        }

        private static bool MatchesMetadataComparison(
            CardExecutionContext context,
            CardDefinition definition,
            CardFilterMetadataComparison comparison)
        {
            if (definition == null || comparison == null)
                return false;

            bool exists = definition.Metadata.TryGetValue(
                comparison.MetadataKey,
                out object metadataValue);

            if (comparison.ComparisonType == CardMetadataComparisonType.Exists)
                return exists;

            if (comparison.ComparisonType == CardMetadataComparisonType.DoesNotExist)
                return !exists;

            if (!exists)
                return false;

            object comparisonValue = comparison.CompareValue.Resolve(context);

            switch (comparison.ComparisonType)
            {
                case CardMetadataComparisonType.Equal:
                    return ValuesEqual(metadataValue, comparisonValue);

                case CardMetadataComparisonType.NotEqual:
                    return !ValuesEqual(metadataValue, comparisonValue);

                case CardMetadataComparisonType.GreaterThan:
                    return CompareNumbers(metadataValue, comparisonValue, result => result > 0);

                case CardMetadataComparisonType.GreaterThanOrEqual:
                    return CompareNumbers(metadataValue, comparisonValue, result => result >= 0);

                case CardMetadataComparisonType.LessThan:
                    return CompareNumbers(metadataValue, comparisonValue, result => result < 0);

                case CardMetadataComparisonType.LessThanOrEqual:
                    return CompareNumbers(metadataValue, comparisonValue, result => result <= 0);

                case CardMetadataComparisonType.ContainsText:
                    return ContainsText(metadataValue, comparisonValue);

                case CardMetadataComparisonType.DoesNotContainText:
                    return !ContainsText(metadataValue, comparisonValue);

                default:
                    return false;
            }
        }

        private static bool ValuesEqual(object left, object right)
        {
            if (left == null || right == null)
                return left == right;

            if (TryConvertToDouble(left, out double leftNumber) &&
                TryConvertToDouble(right, out double rightNumber))
            {
                return Math.Abs(leftNumber - rightNumber) < 0.0001d;
            }

            return string.Equals(
                left.ToString(),
                right.ToString(),
                StringComparison.OrdinalIgnoreCase);
        }

        private static bool CompareNumbers(
            object left,
            object right,
            Func<int, bool> comparison)
        {
            if (!TryConvertToDouble(left, out double leftNumber))
                return false;

            if (!TryConvertToDouble(right, out double rightNumber))
                return false;

            return comparison(leftNumber.CompareTo(rightNumber));
        }

        private static bool ContainsText(object left, object right)
        {
            if (left == null || right == null)
                return false;

            return left
                .ToString()
                .IndexOf(right.ToString(), StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool TryConvertToDouble(object value, out double number)
        {
            try
            {
                number = Convert.ToDouble(value);
                return true;
            }
            catch
            {
                number = 0;
                return false;
            }
        }

        private static bool HasUsableEntries(List<string> values)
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