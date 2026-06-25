using System;
using System.Collections.Generic;

namespace CardGameWeaver.Core
{
    /// <summary>
    /// Random utility helpers for card games.
    /// 
    /// Multiplayer note:
    /// Randomness should eventually be controlled by the authoritative host or server.
    /// Clients should not independently decide shuffle results.
    /// </summary>
    public static class CardGameRandom
    {
        /// <summary>
        /// Shuffles a list using the Fisher Yates algorithm.
        /// 
        /// Passing a seed makes the shuffle deterministic for tests and replays.
        /// </summary>
        public static void Shuffle<T>(IList<T> list, int? seed = null)
        {
            Random random = seed.HasValue ? new Random(seed.Value) : new Random();

            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = random.Next(i + 1);
                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }
    }
}