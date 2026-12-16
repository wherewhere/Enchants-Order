using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

#if WINRT
using Windows.Foundation;
#endif

namespace EnchantsOrder.Models
{
    /// <summary>
    /// The results of ordering enchantments, which contains the penalty, max experience, total experience and steps.
    /// </summary>
    /// <param name="penalty">The penalty of item.</param>
    /// <param name="maxExperience">The max experience level request during enchant.</param>
    /// <param name="totalExperience">The total experience level request during enchant.</param>
    /// <param name="steps">The steps of enchant.</param>
    public sealed class OrderingResults(uint penalty, ulong maxExperience, ulong totalExperience, params EnchantmentStep[] steps) :
#if WINRT
        IStringable
#else
        System.IComparable<OrderingResults>
#endif
#if NET7_0_OR_GREATER
        , System.Numerics.IComparisonOperators<OrderingResults?, OrderingResults?, bool>
#endif
    {
        /// <summary>
        /// Gets item's penalty after all steps.
        /// </summary>
        /// <remarks>After each anvil operation, the resulting item or book's penalty is max(left penalty, right penalty) + 1.</remarks>
        public uint Penalty => penalty;

        /// <summary>
        /// Gets the maximum anvil level cost across all operations.
        /// </summary>
        /// <remarks>Each operation costs the right-hand book's total enchantment experience (sum of Level * Weight) plus the prior-work penalty levels of both books; a penalty p adds 2^p - 1 levels (0 when p is 0).</remarks>
        public ulong MaxExperience => maxExperience;

        /// <summary>
        /// Gets sum of the anvil level costs for all operations, including book combinations and applying each completed book to the item.
        /// </summary>
        /// <remarks>Refer to <see cref="MaxExperience"/> for the per-operation cost calculation.</remarks>
        public ulong TotalExperience => totalExperience;

        /// <summary>
        /// Gets the ordered steps describe how to apply enchantments to the item.
        /// </summary>
        /// <remarks>Apply each step's resulting enchantment book in sequence.</remarks>
        public EnchantmentStep[] Steps => steps;

        /// <summary>
        /// Gets the status whether it is too expensive.
        /// </summary>
        /// <remarks>Too expensive because max experience level max than 39.</remarks>
        public bool IsTooExpensive => MaxExperience > max_experience;

        /// <summary>
        /// Gets the status whether it is too many penalty.
        /// </summary>
        /// <remarks>Max penalty max than 6 so that you cannot enchant any more.</remarks>
        public bool IsTooManyPenalty => Penalty > max_penalty;

        /// <inheritdoc/>
        public override string ToString()
        {
            StringBuilder builder = new();
            foreach (EnchantmentStep step in steps)
            {
                _ = builder.AppendLine(step.ToString());
            }
            _ = builder.AppendLine($"Penalty Level: {penalty}")
                       .AppendLine($"Max Experience Level: {maxExperience}")
                       .Append($"Total Experience Level: {totalExperience}");
            if (IsTooExpensive)
            {
                _ = builder.AppendLine().Append("Too Expensive!");
            }
            return builder.ToString();
        }

        /// <inheritdoc/>
        public int CompareTo(OrderingResults? other)
        {
            if (other is null) { return 1; }
            int value;
            if ((value = penalty.CompareTo(other.Penalty)) == 0)
            {
                if ((value = totalExperience.CompareTo(other.TotalExperience)) == 0)
                {
                    if ((value = maxExperience.CompareTo(other.MaxExperience)) == 0)
                    {
                        [MethodImpl((MethodImplOptions)0x100)]
                        static int GetStepNum(params EnchantmentStep[] steps)
                        {
                            static int selector(EnchantmentStep step) => step.Count;
                            return steps.Sum(selector);
                        }
                        value = GetStepNum(steps).CompareTo(GetStepNum(other.Steps));
                    }
                }
            }
            return value;
        }

#if !WINRT
        /// <summary>
        /// Determines whether one <see cref="OrderingResults"/> instance is greater than another.
        /// </summary>
        /// <param name="left">The first <see cref="OrderingResults"/> instance to compare.</param>
        /// <param name="right">The second <see cref="OrderingResults"/> instance to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is greater than <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator >(OrderingResults? left, OrderingResults? right) => left?.CompareTo(right) > 0;

        /// <summary>
        /// Determines whether one <see cref="OrderingResults"/> instance is greater than or equal to another instance.
        /// </summary>
        /// <param name="left">The first <see cref="OrderingResults"/> instance to compare.</param>
        /// <param name="right">The second <see cref="OrderingResults"/> instance to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is greater than or equal to <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator >=(OrderingResults? left, OrderingResults? right) => left is null ? right is null : left.CompareTo(right) >= 0;

        /// <summary>
        /// Determines whether one <see cref="OrderingResults"/> instance is less than another instance.
        /// </summary>
        /// <param name="left">The first <see cref="OrderingResults"/> instance to compare.</param>
        /// <param name="right">The second <see cref="OrderingResults"/> instance to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is less than <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator <(OrderingResults? left, OrderingResults? right) => left is null ? right is not null : left.CompareTo(right) < 0;

        /// <summary>
        /// Determines whether one <see cref="OrderingResults"/> instance is less than or equal to another instance.
        /// </summary>
        /// <param name="left">The first <see cref="OrderingResults"/> instance to compare.</param>
        /// <param name="right">The second <see cref="OrderingResults"/> instance to compare.</param>
        /// <returns><see langword="true"/> if <paramref name="left"/> is less than or equal to <paramref name="right"/>;
        /// otherwise, <see langword="false"/>.</returns>
        public static bool operator <=(OrderingResults? left, OrderingResults? right) => left is null || left.CompareTo(right) <= 0;
#endif

#if NET7_0_OR_GREATER
        /// <inheritdoc/>
        static bool System.Numerics.IEqualityOperators<OrderingResults?, OrderingResults?, bool>.operator ==(OrderingResults? left, OrderingResults? right) => left?.Equals(right) ?? (right is null);

        /// <inheritdoc/>
        static bool System.Numerics.IEqualityOperators<OrderingResults?, OrderingResults?, bool>.operator !=(OrderingResults? left, OrderingResults? right) => !(left == right);
#endif

        /// <summary>
        /// The max penalty of item.
        /// </summary>
        private const byte max_penalty = 6;

        /// <summary>
        /// The max experience level during enchant.
        /// </summary>
        private const byte max_experience = 39;
    }
}
