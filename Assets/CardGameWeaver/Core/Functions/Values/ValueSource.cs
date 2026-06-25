using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Describes where a function step should read an input value from.
    /// 
    /// ValueSource allows card functions to be reused in many situations.
    /// A value can come from a constant, previous result, named variable,
    /// card metadata, player variable, or game variable.
    /// </summary>
    [Serializable]
    public class ValueSource
    {
        public ValueSourceType SourceType = ValueSourceType.Constant;

        /// <summary>
        /// Used when SourceType is Constant.
        /// </summary>
        public object ConstantValue;

        /// <summary>
        /// Used when SourceType is NamedVariable.
        /// Reads from CardExecutionContext.Variables.
        /// </summary>
        public string VariableName;

        /// <summary>
        /// Used when SourceType is CardMetadata.
        /// Reads from the source card's CardDefinition.Metadata.
        /// </summary>
        public string MetadataKey;

        /// <summary>
        /// Used when SourceType is PlayerVariable.
        /// </summary>
        public string PlayerVariableName;

        /// <summary>
        /// Used when SourceType is GameVariable.
        /// </summary>
        public string GameVariableName;

        /// <summary>
        /// Used when SourceType is PlayerVariable.
        /// If less than 0, the acting player is used.
        /// </summary>
        public int PlayerId = -1;

        public static ValueSource Constant(object value)
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.Constant,
                ConstantValue = value
            };
        }

        public static ValueSource NamedVariable(string variableName)
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.NamedVariable,
                VariableName = variableName
            };
        }

        public static ValueSource PreviousResult()
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.PreviousResult
            };
        }

        public static ValueSource CardMetadata(string metadataKey)
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.CardMetadata,
                MetadataKey = metadataKey
            };
        }

        public static ValueSource PlayerVariable(int playerId, string variableName)
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.PlayerVariable,
                PlayerId = playerId,
                PlayerVariableName = variableName
            };
        }

        public static ValueSource GameVariable(string variableName)
        {
            return new ValueSource
            {
                SourceType = ValueSourceType.GameVariable,
                GameVariableName = variableName
            };
        }

        /// <summary>
        /// Resolves the raw object value from the selected source.
        /// </summary>
        public object Resolve(CardExecutionContext context)
        {
            switch (SourceType)
            {
                case ValueSourceType.Constant:
                    return ConstantValue;

                case ValueSourceType.NamedVariable:
                    return context.GetVariable<object>(VariableName);

                case ValueSourceType.PreviousResult:
                    return context.PreviousResult;

                case ValueSourceType.CardMetadata:
                {
                    CardDefinition definition = context.State.GetCardDefinition(context.SourceCard.DefinitionId);
                    return definition.Metadata.TryGetValue(MetadataKey, out object metadataValue)
                        ? metadataValue
                        : null;
                }

                case ValueSourceType.PlayerVariable:
                {
                    int targetPlayerId = PlayerId >= 0 ? PlayerId : context.ActingPlayerId;
                    PlayerState player = context.State.GetPlayer(targetPlayerId);

                    return player.Variables.TryGetValue(PlayerVariableName, out object playerVariableValue)
                        ? playerVariableValue
                        : null;
                }

                case ValueSourceType.GameVariable:
                {
                    return context.State.Variables.TryGetValue(GameVariableName, out object gameVariableValue)
                        ? gameVariableValue
                        : null;
                }

                default:
                    return null;
            }
        }

        /// <summary>
        /// Resolves and converts the value to a requested type.
        /// Returns fallback if conversion fails.
        /// </summary>
        public T Resolve<T>(CardExecutionContext context, T fallback = default)
        {
            object rawValue = Resolve(context);

            if (rawValue == null)
                return fallback;

            if (rawValue is T typedValue)
                return typedValue;

            try
            {
                return (T)Convert.ChangeType(rawValue, typeof(T));
            }
            catch
            {
                return fallback;
            }
        }
    }
}