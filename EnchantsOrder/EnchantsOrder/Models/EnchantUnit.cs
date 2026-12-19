using EnchantsOrder.Common;
using System;

namespace EnchantsOrder.Models
{
    /// <summary>
    /// Represents an item of enchantment with level, penalty, and history experience.
    /// </summary>
    /// <param name="level">The current level of this enchantment item.</param>
    /// <param name="penalty">The current penalty of this enchantment item.</param>
    /// <param name="stepLevel">The level cost for this step.</param>
    /// <param name="historyLevel">The history level cost of this enchantment item.</param>
    /// <param name="historyExperience">The history experience cost of this enchantment item.</param>
    internal readonly struct EnchantUnit(ulong level = 0, uint penalty = 0, ulong stepLevel = 0, ulong historyLevel = 0, ulong historyExperience = 0)
#if NET7_0_OR_GREATER
        : System.Numerics.IAdditionOperators<EnchantUnit, EnchantUnit, EnchantUnit>
#endif
    {
        /// <summary>
        /// Gets the current level of this enchantment item.
        /// </summary>
        public ulong Level => level;

        /// <summary>
        /// Gets the current penalty of this enchantment item.
        /// </summary>
        public uint Penalty => penalty;

        /// <summary>
        /// Gets the level cost for this step.
        /// </summary>
        public ulong StepLevel => stepLevel;

        /// <summary>
        /// Gets the history level cost of this enchantment item.
        /// </summary>
        public ulong HistoryLevel => historyLevel;

        /// <summary>
        /// Gets the history experience cost of this enchantment item.
        /// </summary>
        public ulong HistoryExperience => historyExperience;

        /// <summary>
        /// Applies an enchantment to the item, optionally adjusting the enchantment by a specified penalty.
        /// </summary>
        /// <param name="penalty">The penalty value to apply to the enchantment. The penalty reduces the effectiveness of the enchantment. The
        /// default is 0.</param>
        /// <returns>An <see cref="EnchantUnit"/> representing the result of the enchantment after applying the specified penalty.</returns>
        public EnchantUnit EnchantItem(uint penalty = 0) => new EnchantUnit(0, penalty) + this;

        /// <inheritdoc/>
        public override string ToString() => $"Level:{Level} Penalty:{Penalty}";

        /// <summary>
        /// Determines whether one <see cref="EnchantUnit"/> instance is greater than or equal to another instance.
        /// </summary>
        /// <param name="left">The first <see cref="EnchantUnit"/> to compare.</param>
        /// <param name="right">The second <see cref="EnchantUnit"/> to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator >=(EnchantUnit left, EnchantUnit right) => right <= left;

        /// <summary>
        /// Determines whether one <see cref="EnchantUnit"/> instance is less than or equal to another instance.
        /// </summary>
        /// <param name="left">The first <see cref="EnchantUnit"/> to compare.</param>
        /// <param name="right">The second <see cref="EnchantUnit"/> to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is less than or equal to <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator <=(EnchantUnit left, EnchantUnit right) => left.HistoryExperience < right.HistoryExperience || (left.HistoryExperience == right.HistoryExperience && left.HistoryLevel <= right.HistoryLevel);

        /// <summary>
        /// Adds two <see cref="EnchantUnit"/> instances, combining their levels and penalties according to enchantment rules.
        /// </summary>
        /// <param name="left">The first <see cref="EnchantUnit"/> to add.</param>
        /// <param name="right">The second <see cref="EnchantUnit"/> to add.</param>
        /// <returns>A new <see cref="EnchantUnit"/> representing the combined result of the two input units.</returns>
        /// <exception cref="OverflowException">Thrown when the combined level, penalty, or accumulated experience exceeds the supported numeric range.</exception>
        public static EnchantUnit operator +(EnchantUnit left, EnchantUnit right)
        {
            checked
            {
                ulong level = left.Level + right.Level;
                uint penalty = Math.Max(left.Penalty, right.Penalty) + 1;
                ulong stepLevel = right.Level + Extensions.PenaltyToLevel(left.Penalty) + Extensions.PenaltyToLevel(right.Penalty);
                ulong historyLevel = stepLevel + left.HistoryLevel + right.HistoryLevel;
                ulong historyExperience = Extensions.LevelToExperience(stepLevel) + left.HistoryExperience + right.HistoryExperience;
                return new EnchantUnit(level, penalty, stepLevel, historyLevel, historyExperience);
            }
        }
    }
}
