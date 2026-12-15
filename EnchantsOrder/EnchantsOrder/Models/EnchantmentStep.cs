using System.Collections;
using System.Collections.Generic;
using System.Text;

#if WINRT
using Windows.Foundation;
#endif

namespace EnchantsOrder.Models
{
    /// <summary>
    /// The information of an enchant step, which contains a list of enchantments in this step.
    /// </summary>
    /// <remarks>The listed enchantments make up one step and are combined into a single book. Recursively split the
    /// list at the largest power of two smaller than its size and join the resulting groups with <c>+</c>;
    /// parentheses show pairwise groupings and which combinations to perform first. <c>A + B</c> means apply book
    /// <c>B</c> to book <c>A</c> in an anvil, with <c>A</c> on the left and <c>B</c> on the right.
    /// Use <see cref="ToExpression"/> to get this step's enchantment expression.</remarks>
    /// <param name="step">The index of this step.</param>
    /// <param name="enchantments">The <see cref="IReadOnlyList{T}"/> of enchantments in this step.</param>
    public sealed class EnchantmentStep(
        uint step,
#if SILVERLIGHT || WINDOWSPHONE7_0 || (NETFRAMEWORK && !NET45_OR_GREATER)
        params IList<IEnchantment> enchantments
#else
        params IReadOnlyList<IEnchantment> enchantments
#endif
        ) : IReadOnlyList<IEnchantment>
#if WINRT
        , IStringable
#endif
    {
#if !WINRT && !SILVERLIGHT && !WINDOWSPHONE7_0 && (!NETFRAMEWORK || NET45_OR_GREATER)
        /// <summary>
        /// Initializes a new instance of the <see cref="EnchantmentStep"/> class.
        /// </summary>
        /// <param name="step">The index of step.</param>
        /// <param name="enchantments">The <see cref="IReadOnlyList{T}"/> of enchantments in this step.</param>
        [System.Runtime.CompilerServices.OverloadResolutionPriority(-1)]
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        public EnchantmentStep(uint step, params IList<IEnchantment> enchantments) : this(step, (IReadOnlyList<IEnchantment>)enchantments)
        {
        }
#endif

        /// <inheritdoc/>
        public int Count => enchantments.Count;

        /// <inheritdoc/>
        public IEnchantment this[int index] => enchantments[index];

        /// <summary>
        /// Gets the index of this step.
        /// </summary>
        public uint Step => step;

        /// <inheritdoc/>
        public override string ToString()
        {
            StringBuilder builder = new();
            _ = builder.Append("Step ").Append(Step).Append(": ");
            AppendExpression(builder, 0, (uint)enchantments.Count, true);
            return builder.ToString();
        }

        /// <summary>
        /// Gets the expression of this enchantment step.
        /// </summary>
        public string ToExpression()
        {
            StringBuilder builder = new();
            AppendExpression(builder, 0, (uint)enchantments.Count, true);
            return builder.ToString();
        }

        private void AppendExpression(StringBuilder builder, int start, uint count, bool isRoot = false)
        {
            switch (count)
            {
                case 0:
                    return;
                case 1:
                    _ = builder.Append(enchantments[start]);
                    return;
                default:
                    uint leftCount = 1, temp = 1;
                    while ((temp <<= 1) < count)
                    {
                        leftCount = temp;
                    }
                    uint rightCount = count - leftCount;
                    if (!isRoot) { _ = builder.Append('('); }
                    AppendExpression(builder, start, leftCount);
                    _ = builder.Append(" + ");
                    AppendExpression(builder, start + (int)leftCount, rightCount);
                    if (!isRoot) { _ = builder.Append(')'); }
                    return;
            }
        }

        /// <inheritdoc/>
        public IEnumerator<IEnchantment> GetEnumerator() => enchantments.GetEnumerator();

        /// <inheritdoc/>
        IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)enchantments).GetEnumerator();
    }
}
