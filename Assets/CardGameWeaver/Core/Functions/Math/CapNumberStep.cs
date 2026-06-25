using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Clamps a numeric value to a maximum.
    /// 
    /// Example:
    /// A card scores 2 points per Soldier, maximum 10 points.
    /// Count Soldiers produces 6.
    /// Multiply by 2 produces 12.
    /// Cap Number limits 12 to 10.
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.math.cap_number",
        "Cap Number",
        CardFunctionCategory.Math,
        "Limits a numeric input to a maximum value.")]
    public class CapNumberStep : CardFunctionStep
    {
        /// <summary>
        /// Value to cap.
        /// Defaults to the previous function result.
        /// </summary>
        public ValueSource Input = ValueSource.PreviousResult();

        /// <summary>
        /// Highest allowed value.
        /// </summary>
        public int Maximum = 0;

        public CapNumberStep()
        {
            StepName = "Cap Number";
        }

        public CapNumberStep(ValueSource input, int maximum, string storeResultAs)
        {
            StepName = "Cap Number";
            Input = input;
            Maximum = maximum;
            StoreResultAs = storeResultAs;
        }

        public override void Execute(CardExecutionContext context)
        {
            int value = Input.Resolve<int>(context, 0);
            int result = value > Maximum ? Maximum : value;

            context.SetResult(result, StoreResultAs);
            context.AddDebug($"Capped {value} at {Maximum}. Result: {result}.");
        }
    }
}