using System;
using System.Collections.Generic;
using System.Reflection;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Registry of available card function step types.
    /// 
    /// The registry scans assemblies for CardFunctionStep classes marked with
    /// CardFunctionAttribute. This makes the function system extensible without
    /// requiring users to edit framework code.
    /// </summary>
    public static class CardFunctionRegistry
    {
        private static readonly Dictionary<string, CardFunctionMetadata> FunctionsById = new();
        private static readonly Dictionary<Type, CardFunctionMetadata> FunctionsByType = new();

        private static bool hasScanned;

        /// <summary>
        /// Returns all discovered function metadata.
        /// </summary>
        public static IReadOnlyCollection<CardFunctionMetadata> GetAllFunctions()
        {
            EnsureScanned();
            return FunctionsById.Values;
        }

        /// <summary>
        /// Attempts to get function metadata by stable function id.
        /// </summary>
        public static bool TryGetById(string functionId, out CardFunctionMetadata metadata)
        {
            EnsureScanned();
            return FunctionsById.TryGetValue(functionId, out metadata);
        }

        /// <summary>
        /// Attempts to get function metadata by C# step type.
        /// </summary>
        public static bool TryGetByType(Type stepType, out CardFunctionMetadata metadata)
        {
            EnsureScanned();
            return FunctionsByType.TryGetValue(stepType, out metadata);
        }

        /// <summary>
        /// Creates a new function step instance from a registered function id.
        /// 
        /// This is useful for future editor add menus.
        /// </summary>
        public static CardFunctionStep CreateStep(string functionId)
        {
            EnsureScanned();

            if (!FunctionsById.TryGetValue(functionId, out CardFunctionMetadata metadata))
                throw new KeyNotFoundException($"No card function is registered with id '{functionId}'.");

            return (CardFunctionStep)Activator.CreateInstance(metadata.StepType);
        }

        /// <summary>
        /// Clears and rescans available function steps.
        /// Useful in editor tooling after scripts reload.
        /// </summary>
        public static void Rescan()
        {
            FunctionsById.Clear();
            FunctionsByType.Clear();
            hasScanned = false;
            EnsureScanned();
        }

        private static void EnsureScanned()
        {
            if (hasScanned)
                return;

            hasScanned = true;

            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach (Assembly assembly in assemblies)
            {
                Type[] types;

                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException exception)
                {
                    types = exception.Types;
                }

                foreach (Type type in types)
                {
                    if (type == null)
                        continue;

                    if (type.IsAbstract)
                        continue;

                    if (!typeof(CardFunctionStep).IsAssignableFrom(type))
                        continue;

                    CardFunctionAttribute attribute = type.GetCustomAttribute<CardFunctionAttribute>();

                    if (attribute == null)
                        continue;

                    Register(type, attribute);
                }
            }
        }

        private static void Register(Type type, CardFunctionAttribute attribute)
        {
            if (FunctionsById.ContainsKey(attribute.FunctionId))
                throw new InvalidOperationException($"Duplicate card function id: '{attribute.FunctionId}'.");

            CardFunctionMetadata metadata = new CardFunctionMetadata(
                attribute.FunctionId,
                attribute.DisplayName,
                attribute.Category,
                attribute.Description,
                type);

            FunctionsById[attribute.FunctionId] = metadata;
            FunctionsByType[type] = metadata;
        }
    }
}