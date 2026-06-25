using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Multiplies a numeric value by a fixed multiplier.
    /// 
    /// This is useful for scoring formulas.
    /// Example:
    /// Count Soldiers produces 3.
    /// Multiply by 2 produces 6 bonus points.
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.math.multiply_number",
        "Multiply Number",
        CardFunctionCategory.Math,
        "Multiplies a numeric input by a fixed multiplier.")]
    public class MultiplyNumberStep : CardFunctionStep
    {
        /// <summary>
        /// Value to multiply.
        /// Defaults to the previous function result.
        /// </summary>
        public ValueSource Input = ValueSource.PreviousResult();

        /// <summary>
        /// Number to multiply the input by.
        /// </summary>
        public int Multiplier = 1;

        public MultiplyNumberStep()
        {
            StepName = "Multiply Number";
        }

        public MultiplyNumberStep(ValueSource input, int multiplier, string storeResultAs)
        {
            StepName = "Multiply Number";
            Input = input;
            Multiplier = multiplier;
            StoreResultAs = storeResultAs;
        }

        public override void Execute(CardExecutionContext context)
        {
            int value = Input.Resolve<int>(context, 0);
            int result = value * Multiplier;

            context.SetResult(result, StoreResultAs);
            context.AddDebug($"Multiplied {value} by {Multiplier}. Result: {result}.");
        }
    }
}