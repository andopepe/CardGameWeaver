using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Branches a function chain based on a numeric comparison.
    /// 
    /// This provides early support for if then else logic.
    /// 
    /// Example:
    /// If soldierCount is at least 3:
    ///     Gain 8 points
    /// Else:
    ///     Gain 2 points
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.branching.if_number_comparison",
        "If Number Comparison",
        CardFunctionCategory.Branching,
        "Runs then or else steps based on a numeric comparison.")]
    public class IfNumberComparisonStep : CardFunctionStep
    {
        /// <summary>
        /// Left side of the comparison.
        /// Defaults to the previous result.
        /// </summary>
        public ValueSource Left = ValueSource.PreviousResult();

        /// <summary>
        /// Comparison operator.
        /// </summary>
        public NumberComparisonType Comparison = NumberComparisonType.GreaterThanOrEqual;

        /// <summary>
        /// Right side of the comparison.
        /// </summary>
        public ValueSource Right = ValueSource.Constant(0);

        /// <summary>
        /// Steps executed when the comparison passes.
        /// </summary>
        public List<CardFunctionStep> ThenSteps = new();

        /// <summary>
        /// Steps executed when the comparison fails.
        /// </summary>
        public List<CardFunctionStep> ElseSteps = new();

        public IfNumberComparisonStep()
        {
            StepName = "If Number Comparison";
        }

        public IfNumberComparisonStep(
            ValueSource left,
            NumberComparisonType comparison,
            ValueSource right)
        {
            StepName = "If Number Comparison";
            Left = left;
            Comparison = comparison;
            Right = right;
        }

        public override void Execute(CardExecutionContext context)
        {
            int leftValue = Left.Resolve<int>(context, 0);
            int rightValue = Right.Resolve<int>(context, 0);

            bool passed = Comparison switch
            {
                NumberComparisonType.Equal => leftValue == rightValue,
                NumberComparisonType.NotEqual => leftValue != rightValue,
                NumberComparisonType.GreaterThan => leftValue > rightValue,
                NumberComparisonType.GreaterThanOrEqual => leftValue >= rightValue,
                NumberComparisonType.LessThan => leftValue < rightValue,
                NumberComparisonType.LessThanOrEqual => leftValue <= rightValue,
                _ => false
            };

            context.SetResult(passed, StoreResultAs);
            context.AddDebug($"If comparison: {leftValue} {Comparison} {rightValue} = {passed}.");

            List<CardFunctionStep> branch = passed ? ThenSteps : ElseSteps;

            foreach (CardFunctionStep step in branch)
            {
                if (step == null || !step.Enabled)
                    continue;

                context.AddDebug($"Branch step: {step.GetType().Name}");
                step.Execute(context);
            }
        }
    }
}