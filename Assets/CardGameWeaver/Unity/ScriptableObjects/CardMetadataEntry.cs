using System;
using UnityEngine;

namespace CardGameWeaver.Unity
{
    /// <summary>
    /// Unity serializable key value entry for card metadata.
    /// 
    /// Unity does not serialize Dictionary string object cleanly in the Inspector,
    /// so card assets use a list of CardMetadataEntry values instead.
    /// </summary>
    [Serializable]
    public class CardMetadataEntry
    {
        [SerializeField] private string key;
        [SerializeField] private CardMetadataValueType valueType = CardMetadataValueType.Int;

        [SerializeField] private int intValue;
        [SerializeField] private float floatValue;
        [SerializeField] private string stringValue;
        [SerializeField] private bool boolValue;

        /// <summary>
        /// Metadata key.
        /// Examples: coreValue, cost, attack, health.
        /// </summary>
        public string Key => key;

        /// <summary>
        /// Selected metadata value type.
        /// </summary>
        public CardMetadataValueType ValueType => valueType;

        /// <summary>
        /// Returns the selected value as an object for core metadata.
        /// </summary>
        public object GetValue()
        {
            return valueType switch
            {
                CardMetadataValueType.Int => intValue,
                CardMetadataValueType.Float => floatValue,
                CardMetadataValueType.String => stringValue,
                CardMetadataValueType.Bool => boolValue,
                _ => null
            };
        }
    }
}