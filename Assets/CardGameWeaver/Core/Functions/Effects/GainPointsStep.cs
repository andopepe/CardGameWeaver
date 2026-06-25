using System;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Adds points to a player.
    /// 
    /// This step updates the points variable through CardExecutionContext so that
    /// a PlayerVariableChangedEvent is produced for visuals, multiplayer, replay,
    /// and debugging.
    /// </summary>
    [Serializable]
    [CardFunction(
        "core.effect.gain_points",
        "Gain Points",
        CardFunctionCategory.Effect,
        "Adds points to a player and emits a PlayerVariableChangedEvent.")]
    public class GainPointsStep : CardFunctionStep
    {
        /// <summary>
        /// Player who should gain points.
        /// Use -1 to target the acting player.
        /// </summary>
        public int TargetPlayerId = -1;

        /// <summary>
        /// Amount of points to gain.
        /// Can be constant, previous result, named variable, metadata, or another value source.
        /// </summary>
        public ValueSource Amount = ValueSource.PreviousResult();

        public GainPointsStep()
        {
            StepName = "Gain Points";
        }

        public GainPointsStep(int targetPlayerId, ValueSource amount)
        {
            StepName = "Gain Points";
            TargetPlayerId = targetPlayerId;
            Amount = amount;
        }

        public override void Execute(CardExecutionContext context)
        {
            int playerId = TargetPlayerId >= 0 ? TargetPlayerId : context.ActingPlayerId;
            int amount = Amount.Resolve<int>(context, 0);

            PlayerState player = context.State.GetPlayer(playerId);
            int oldPoints = player.GetPoints();
            int newPoints = oldPoints + amount;

            context.ChangePlayerVariable(
                playerId,
                CardGameWeaverConstants.PointsVariable,
                newPoints,
                amount,
                context.SourceCard.InstanceId);

            context.SetResult(newPoints, StoreResultAs);
            context.AddDebug($"Player {playerId} gained {amount} points. Total: {newPoints}.");
        }
    }
}