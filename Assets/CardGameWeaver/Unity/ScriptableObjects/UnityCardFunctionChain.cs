using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using CardGameWeaver.Core;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Unity serializable wrapper around a core CardFunctionChain.
    /// 
    /// Function steps are stored with SerializeReference on the owning card asset.
    /// </summary>
    [Serializable]
    public class UnityCardFunctionChain
    {
        public string ChainName => string.IsNullOrWhiteSpace(chainName)
            ? "Unnamed Chain"
            : chainName;

        public CardFunctionTrigger Trigger => trigger;

        [UnityEngine.SerializeField] private string chainName = "New Function Chain";
        [UnityEngine.SerializeField] private CardFunctionTrigger trigger = CardFunctionTrigger.Manual;

        [UnityEngine.SerializeReference]
        private List<CardFunctionStep> steps = new();

        public IReadOnlyList<CardFunctionStep> Steps => steps;

        public CardFunctionChain ToCoreChain()
        {
            CardFunctionChain chain = new CardFunctionChain(ChainName, trigger);

            foreach (CardFunctionStep step in steps)
            {
                if (step == null)
                    continue;

                chain.Steps.Add(step);
            }

            return chain;
        }

        /// <summary>
        /// Returns authoring validation messages for this function chain.
        /// These messages are surfaced by CardDefinitionAsset validation.
        /// </summary>
        public List<string> ValidateChain()
        {
            List<string> messages = new();

            if (steps == null)
            {
                messages.Add("Steps list is null.");
                return messages;
            }

            for (int i = 0; i < steps.Count; i++)
            {
                CardFunctionStep step = steps[i];

                if (step == null)
                {
                    messages.Add($"Step {i} is null.");
                    continue;
                }

                foreach (CardFilter filter in FindFilters(step))
                {
                    foreach (string filterMessage in filter.ValidateFilter())
                    {
                        messages.Add(
                            $"Step {i} '{GetStepLabel(step)}': {filterMessage}");
                    }
                }
            }

            CardFunctionStep firstEnabledStep = GetFirstEnabledStep();

            if (firstEnabledStep != null && ObjectUsesPreviousResult(firstEnabledStep))
            {
                messages.Add(
                    $"Step '{GetStepLabel(firstEnabledStep)}' is the first enabled step, it cannot use Previous Result as an input.");
            }

            return messages;
        }

        private CardFunctionStep GetFirstEnabledStep()
        {
            if (steps == null)
                return null;

            foreach (CardFunctionStep step in steps)
            {
                if (step == null)
                    continue;

                if (!step.Enabled)
                    continue;

                return step;
            }

            return null;
        }

        private static string GetStepLabel(CardFunctionStep step)
        {
            if (step == null)
                return "Missing Step";

            if (!string.IsNullOrWhiteSpace(step.StepName))
                return step.StepName;

            return step.GetType().Name;
        }

        private static IEnumerable<CardFilter> FindFilters(object value)
        {
            if (value == null)
                yield break;

            if (value is CardFilter filter)
            {
                yield return filter;
                yield break;
            }

            Type type = value.GetType();

            if (ShouldStopReflection(type))
                yield break;

            if (value is IEnumerable enumerable && value is not string)
            {
                foreach (object item in enumerable)
                {
                    foreach (CardFilter nestedFilter in FindFilters(item))
                        yield return nestedFilter;
                }

                yield break;
            }

            foreach (FieldInfo field in GetSerializableFields(type))
            {
                object fieldValue = field.GetValue(value);

                foreach (CardFilter nestedFilter in FindFilters(fieldValue))
                    yield return nestedFilter;
            }
        }

        private static bool ObjectUsesPreviousResult(object value)
        {
            if (value == null)
                return false;

            if (value is ValueSource valueSource)
                return valueSource.SourceType == ValueSourceType.PreviousResult;

            Type type = value.GetType();

            if (ShouldStopReflection(type))
                return false;

            if (value is IEnumerable enumerable && value is not string)
            {
                foreach (object item in enumerable)
                {
                    if (ObjectUsesPreviousResult(item))
                        return true;
                }

                return false;
            }

            foreach (FieldInfo field in GetSerializableFields(type))
            {
                object fieldValue = field.GetValue(value);

                if (ObjectUsesPreviousResult(fieldValue))
                    return true;
            }

            return false;
        }

        private static IEnumerable<FieldInfo> GetSerializableFields(Type type)
        {
            FieldInfo[] fields = type.GetFields(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic);

            foreach (FieldInfo field in fields)
            {
                if (field.IsStatic)
                    continue;

                if (field.IsNotSerialized)
                    continue;

                yield return field;
            }
        }

        private static bool ShouldStopReflection(Type type)
        {
            if (type == null)
                return true;

            if (type.IsPrimitive || type.IsEnum)
                return true;

            if (type == typeof(string))
                return true;

            if (type == typeof(decimal))
                return true;

            return false;
        }
    }
}