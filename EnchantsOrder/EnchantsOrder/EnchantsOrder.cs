using EnchantsOrder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

#if WINRT
using Windows.Foundation.Metadata;
#else
using System.ComponentModel;
#endif

namespace EnchantsOrder
{
    /// <summary>
    /// The tool to order the enchantments.
    /// </summary>
    public static class EnchantsOrder
    {
        /// <summary>
        /// Ordering the enchantments.
        /// </summary>
        /// <inheritdoc cref="Ordering{T}(IEnumerable{T}, byte)"/>
#if WINRT
        [Overload(nameof(Ordering))]
#else
        [EditorBrowsable(EditorBrowsableState.Never)]
#endif
        [MethodImpl((MethodImplOptions)0x100)]
        public static OrderingResults Ordering(this IEnumerable<IEnchantment> wantedList) => wantedList.Ordering<IEnchantment>();

        /// <param name="wantedList">Enchantments you want to enchant.</param>
        /// <param name="initialPenalty">The penalty of your item which you want to enchant, should be between 0 and 30.</param>
        /// <inheritdoc cref="Ordering{T}(IEnumerable{T}, byte)"/>
#if WINRT
        [DefaultOverload, Overload("OrderingWithPenalty")]
#else
        [EditorBrowsable(EditorBrowsableState.Never)]
#endif
        [MethodImpl((MethodImplOptions)0x100)]
        public static OrderingResults Ordering(this IEnumerable<IEnchantment> wantedList, byte initialPenalty) => wantedList.Ordering<IEnchantment>(initialPenalty);

        /// <summary>
        /// Ordering the enchantments with initial penalty.
        /// </summary>
        /// <typeparam name="T">The type of enchantment.</typeparam>
        /// <param name="wantedList">Enchantments you want to enchant.</param>
        /// <param name="initialPenalty">The penalty of your item which you want to enchant, should be between 0 and 30, default is <see langword="0"/>.</param>
        /// <returns>The step list and some eigenvalue of this result.</returns>
        /// <exception cref="ArgumentNullException">The <paramref name="wantedList"/> you want to enchant is null.</exception>
        /// <exception cref="ArgumentException">The <paramref name="wantedList"/> you want to enchant is empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The <paramref name="initialPenalty"/> is greater than 30.</exception>
        [OverloadResolutionPriority(1)]
#if WINRT
        internal
#else
        public
#endif
            static OrderingResults Ordering<T>(this IEnumerable<T> wantedList, byte initialPenalty = 0) where T : IEnchantment
        {
            ArgumentNullException.ThrowIfNull(wantedList);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(initialPenalty, 30);

            List<T> sortedList = [.. wantedList];
            if (sortedList.Count <= 0)
            {
                throw new ArgumentException("Cannot enchant: No enchantment given.", nameof(wantedList));
            }

            // generate base enchantment level list
            // i.e. add the sum of penalty level by item and merged books
            // also, count the max step
            uint totalEnchantment = (uint)sortedList.Count;
            List<uint> maxSteps = EnchantLayer(totalEnchantment, initialPenalty, out uint finalPenalty);

            // get the xp required and into be enchanted it
            static int comparison(T x, T y) => y.CompareTo(x);
            sortedList.Sort(comparison);
            ulong[] numList = new ulong[sortedList.Count];
            for (int i = 0; i < sortedList.Count; i++)
            {
                numList[i] = sortedList[i].Experience;
            }

            List<ulong>[] orderingSteps = OrderEnchants(numList, maxSteps, initialPenalty);
            EnchantUnit[] levelList = orderingSteps.ComputeExperience();
            ulong[] xpList = levelList.GetLevelList(initialPenalty);
            ulong xpSum = levelList.GetHistoryLevel(initialPenalty);

            ulong xpMax = xpList.Max();
            EnchantmentStep[] ordering = new EnchantmentStep[orderingSteps.Length];

            // penalty of merged books
            for (int i = 0; i < orderingSteps.Length;)
            {
                List<ulong> step = orderingSteps[i];
                IEnchantment[] enchantments = new IEnchantment[step.Count];
                ordering[i++] = new EnchantmentStep((uint)i, enchantments);
                // penalty for merge book

                // list steps with name
                for (int j = 0; j < step.Count; j++)
                {
                    ulong xp = step[j];
                    for (int k = 0; k < sortedList.Count; k++)
                    {
                        T enchantment = sortedList[k];
                        if (enchantment.Experience == xp)
                        {
                            enchantments[j] = enchantment;
                            sortedList.RemoveAt(k);
                            break;
                        }
                    }
                }
            }

            return new OrderingResults(finalPenalty, xpMax, xpSum, ordering);
        }

        /// <summary>
        /// Distributes a total enchantment value into layers based on an incremental step penalty.
        /// </summary>
        /// <param name="totalEnchantment">The total amount of enchantment to be distributed across layers.</param>
        /// <param name="initialPenalty">The initial penalty applied to the step calculation.</param>
        /// <param name="finalPenalty">Outputs the final penalty value after distributing all enchantments into layers.</param>
        /// <returns>A list of unsigned integers where each element represents the enchantment value for a specific layer. The sum of all
        /// elements equals <paramref name="totalEnchantment"/>.</returns>
        /// <exception cref="OverflowException">Thrown when the calculation of the enchantment count exceeds the range of an integer.</exception>
        private static List<uint> EnchantLayer(uint totalEnchantment, byte initialPenalty, out uint finalPenalty)
        {
            List<uint> maxSteps = [];
            finalPenalty = initialPenalty;
            // Distribute the remaining enchantments into layers whose capacities double each step.
            // Each layer can hold up to 2^step enchantments; stop when all enchantments are allocated.
            while (totalEnchantment > 0)
            {
                // Determine how many enchantments this layer will take (capped by remaining total)
                uint enchantmentCount = Math.Min(totalEnchantment, (uint)checked((int)(1u << (int)finalPenalty++)));
                maxSteps.Add(enchantmentCount);
                totalEnchantment -= enchantmentCount;
            }
            return maxSteps;
        }

        /// <summary>
        /// Distributes the elements of the specified list into groups based on the provided step limits, ordering the
        /// groups to balance their sums.
        /// </summary>
        /// <param name="numList">The sequence of numbers to be distributed into groups, sorted in ascending order.</param>
        /// <param name="maxSteps">A list specifying the maximum number of elements that each group can contain. Each value represents the
        /// capacity for the corresponding group and must be non-negative.</param>
        /// <param name="initialPenalty">The initial penalty value used in the sum calculation for ordering the steps. This value is added to the
        /// step index during computation.</param>
        /// <returns>An array of lists, where each list contains the numbers assigned to a group. The order of the array
        /// corresponds to the order of the step limits provided in <paramref name="maxSteps"/>.</returns>
        private static List<ulong>[] OrderWithGreedy(ulong[] numList, List<uint> maxSteps, uint initialPenalty)
        {
            // Create temporary copies to avoid modifying the input collections
            uint[] tempSteps = [.. maxSteps];
            List<ulong>[] orderingSteps = new List<ulong>[tempSteps.Length];

            // Greedy algorithm: iterate from highest to lowest value
            // Assign each enchantment to the step with the minimum remaining capacity
            for (int i = numList.Length; i > 0;)
            {
                // Find the step with the minimum remaining capacity (greedy choice)
                // This ensures we fill steps evenly and minimize experience cost
                int step = 0;
                for (int j = 1; j < tempSteps.Length; j++)
                {
                    if (tempSteps[j] < tempSteps[step]) { step = j; }
                }
                List<ulong> list = orderingSteps[step] ??= [];
                ulong toBeEnchanted = numList[--i];

                // Add the enchantment to the selected step and decrease its capacity
                list.Add(toBeEnchanted);
                tempSteps[step]--;

                if (tempSteps[step] == 0)
                {
                    tempSteps[step] = uint.MaxValue;
                }
            }

            // Optimize adjacent steps based on their sizes and calculated experience costs
            return orderingSteps.OrderBySum(initialPenalty);
        }

        /// <summary>
        /// Reorders the specified array of steps based on a custom sum calculation that incorporates an initial penalty
        /// value.
        /// </summary>
        /// <param name="orderingSteps">An array of lists, where each list represents a step containing unsigned long values to be ordered.</param>
        /// <param name="initialPenalty">The initial penalty value used in the sum calculation for ordering the steps. This value is added to the
        /// step index during computation.</param>
        /// <returns>The reordered array of steps, sorted according to the custom sum logic. The returned array is the same
        /// instance as the input array, with elements potentially rearranged.</returns>
        private static List<ulong>[] OrderBySum(this List<ulong>[] orderingSteps, uint initialPenalty)
        {
            // Iterate backward through the ordered steps to compare each step with its predecessor.
            // The goal is to swap adjacent steps when the later step has fewer elements but incurs
            // a higher marginal experience cost, improving overall efficiency.
            for (int i = orderingSteps.Length - 1; i > 0; i--)
            {
                List<ulong> currentStep = orderingSteps[i];
                List<ulong> previousStep = orderingSteps[i - 1];

                // Only evaluate swaps when the later step has fewer enchantments than the previous one.
                if (currentStep.Count < previousStep.Count)
                {
                    uint index = checked(initialPenalty + (uint)i);

                    // Compute the experience level if current/previous steps are applied at their positions.
                    ulong currentSum = currentStep.ComputeExperience().EnchantItem(index).StepLevel;
                    ulong previousSum = previousStep.ComputeExperience().EnchantItem(index - 1).StepLevel;

                    // Swap when moving the larger-cost group later would reduce the total cost more than its size.
                    if (currentSum > previousSum && currentSum - previousSum > (uint)previousStep.Count)
                    {
                        orderingSteps[i] = previousStep;
                        orderingSteps[i - 1] = currentStep;
                    }
                }
            }
            return orderingSteps;
        }

        /// <summary>
        /// Distributes the elements of the input sequence into multiple steps using an alternating high-low selection
        /// pattern, based on the specified maximum counts for each step.
        /// </summary>
        /// <param name="numList">The sequence of unsigned long values to be distributed across steps, sorted in ascending order.</param>
        /// <param name="maxSteps">A list of unsigned integers specifying the number of elements to assign to each step. Each value determines how many
        /// items are selected for the corresponding step.</param>
        /// <returns>An array of lists, where each list contains the unsigned long values assigned to a step. The array length matches the
        /// number of steps specified in <paramref name="maxSteps"/>.</returns>
        private static List<ulong>[] OrderWithAlternating(ulong[] numList, List<uint> maxSteps)
        {
            // Each element in orderingSteps will contain enchantments for that step
            List<ulong>[] orderingSteps = new List<ulong>[maxSteps.Count];

            // Distribute enchantments across steps using an alternating pattern
            // This method alternates between selecting the highest and lowest values
            int left = 0, right = numList.Length - 1;
            for (int i = 0; i < maxSteps.Count; i++)
            {
                uint step = maxSteps[i];
                List<ulong> list = orderingSteps[i] = [with((int)step)];
                // For each enchantment slot in this step
                for (uint j = 1; j <= step; j++)
                {
                    ulong value = (j & 1) == 1 ? numList[right--] : numList[left++];
                    list.Add(value);
                }
            }

            return orderingSteps.OrderBySum();
        }

        /// <summary>
        /// Distributes the sorted elements of the specified sequence into multiple lists according to the provided step
        /// counts, returning the lists ordered by the sum of their elements.
        /// </summary>
        /// <param name="numList">The sequence of unsigned long integers to be distributed, sorted in ascending order.</param>
        /// <param name="maxSteps">A list of unsigned integers specifying the maximum number of elements to assign to each resulting list. Each value
        /// determines the capacity for the corresponding list.</param>
        /// <returns>An array of lists of unsigned long integers, where each list contains up to the specified number of elements from the
        /// sorted input sequence. The resulting array is ordered by the sum of elements in each list.</returns>
        private static List<ulong>[] OrderWithSequential(ulong[] numList, List<uint> maxSteps)
        {
            uint[] tempSteps = [.. maxSteps];
            List<ulong>[] orderingSteps = new List<ulong>[tempSteps.Length];

            for (int i = numList.Length; i > 0;)
            {
                for (int j = 0; j < tempSteps.Length; j++)
                {
                    ref uint step = ref tempSteps[j];
                    if (step > 0)
                    {
                        List<ulong> list = orderingSteps[j] ??= [];
                        list.Add(numList[--i]);
                        step--;
                    }
                }
            }

            return orderingSteps;
        }

        /// <summary>
        /// Reorders the specified array of steps so that, among adjacent steps with equal counts, the step with the
        /// lower sum precedes the one with the higher sum.
        /// </summary>
        /// <param name="orderingSteps">An array of lists of unsigned long integers representing the steps to be ordered. Each list corresponds to a step,
        /// and the array defines their initial order.</param>
        /// <returns>The reordered array of steps, with adjacent steps of equal count arranged so that steps with lower sums come first.</returns>
        private static List<ulong>[] OrderBySum(this List<ulong>[] orderingSteps)
        {
            // Optimize by swapping adjacent steps if they have equal counts
            // and the later step has a higher sum (to minimize experience cost)
            for (int i = orderingSteps.Length - 1; i > 0; i--)
            {
                List<ulong> currentStep = orderingSteps[i];
                List<ulong> previousStep = orderingSteps[i - 1];

                // Only consider swapping steps with identical element counts
                // Different counts indicate different layers in the enchantment tree
                if (currentStep.Count == previousStep.Count)
                {
                    ulong currentSum = 0;
                    ulong previousSum = 0;

                    // Calculate the total experience value for each step
                    for (int j = 0; j < currentStep.Count; j++)
                    {
                        currentSum = checked(currentSum + currentStep[j]);
                        previousSum = checked(previousSum + previousStep[j]);
                    }

                    // Swap if the later step has a higher sum
                    // This places the cheaper operation earlier in the sequence
                    if (currentSum > previousSum)
                    {
                        orderingSteps[i] = previousStep;
                        orderingSteps[i - 1] = currentStep;
                    }
                }
            }
            return orderingSteps;
        }

        /// <summary>
        /// Determines the optimal ordering of enchantments based on the provided parameters.
        /// </summary>
        /// <param name="numList">A collection of numbers representing the items to be enchanted.</param>
        /// <param name="maxSteps">A list of unsigned integers specifying the maximum number of enchantments allowed at each step.</param>
        /// <param name="initialPenalty">The initial penalty value used to calculate the total experience cost.</param>
        /// <returns>An array of lists, where each list represents the items enchanted at a specific step.  The returned ordering
        /// minimizes the total experience cost based on the given parameters.</returns>
        private static List<ulong>[] OrderEnchants(ulong[] numList, List<uint> maxSteps, uint initialPenalty)
        {
            Array.Sort(numList);
            List<ulong>[] list1 = OrderWithGreedy(numList, maxSteps, initialPenalty);
            List<ulong>[] list2 = OrderWithSequential(numList, maxSteps);
            List<ulong>[] list3 = OrderWithAlternating(numList, maxSteps);

            EnchantUnit value1 = GetExperience(list1, initialPenalty);
            EnchantUnit value2 = GetExperience(list2, initialPenalty);
            EnchantUnit value3 = GetExperience(list3, initialPenalty);

            return value1 <= value2
                ? (value1 <= value3 ? list1 : list3)
                : (value2 <= value3 ? list2 : list3);
        }

        /// <summary>
        /// Calculates the total experience based on a sequence of ordered values and an initial penalty.
        /// </summary>
        /// <param name="orderingNum">A collection of collections representing the ordered numeric values used to compute experience.</param>
        /// <param name="initialPenalty">The initial penalty value to be applied to the experience calculation.</param>
        /// <returns>The total calculated experience as an <see cref="EnchantUnit"/>.</returns>
        private static EnchantUnit GetExperience(List<ulong>[] orderingNum, uint initialPenalty)
        {
            EnchantUnit[] xpList = orderingNum.ComputeExperience();
            EnchantUnit item = new(0, initialPenalty);
            foreach (EnchantUnit level in xpList)
            {
                item += level;
            }
            return item;
        }

        /// <summary>
        /// Computes a list of experience values by processing a series of ordered steps.
        /// </summary>
        /// <param name="orderingSteps">A collection of collections, where each inner collection represents a sequence of numeric values to be
        /// processed into experience items.</param>
        /// <returns>A list of <see cref="EnchantUnit"/> objects, where each object represents the final computed experience
        /// value for a corresponding sequence of steps.</returns>
        private static EnchantUnit[] ComputeExperience(this List<ulong>[] orderingSteps)
        {
            EnchantUnit[] xpList = new EnchantUnit[orderingSteps.Length];
            for (int i = 0; i < orderingSteps.Length; i++)
            {
                xpList[i] = orderingSteps[i].ComputeExperience();
            }
            return xpList;
        }

        /// <summary>
        /// Aggregates a single enchantment step into one <see cref="EnchantUnit"/> by iteratively
        /// pairing and merging adjacent units until a single result remains (balanced reduction).
        /// </summary>
        /// <param name="orderingStep">
        /// The experience values that compose a single step. Must contain at least one element.
        /// </param>
        /// <returns>
        /// The combined <see cref="EnchantUnit"/> representing the merged result for this step.
        /// </returns>
        private static EnchantUnit ComputeExperience(this List<ulong> orderingStep)
        {
            // Initialize leaf nodes from raw experience values
            EnchantUnit[] temp = new EnchantUnit[orderingStep.Count];
            for (int j = 0; j < orderingStep.Count; j++)
            {
                temp[j] = new EnchantUnit(orderingStep[j]);
            }

            // Iteratively reduce by pairwise merging (a + b), carrying the last forward if count is odd
            while (temp.Length > 1)
            {
                EnchantUnit[] result = new EnchantUnit[(temp.Length + 1) >> 1];
                for (int j = 0, k = 0; j < temp.Length; j++, k++)
                {
                    EnchantUnit first = temp[j];
                    result[k] = ++j < temp.Length ? first + temp[j] : first;
                }
                temp = result;
            }

            // Return the final aggregate unit
            return temp[0];
        }

        /// <summary>
        /// Calculates a list of experience levels based on the provided enchantment items and an initial penalty.
        /// </summary>
        /// <param name="xpList">A list of <see cref="EnchantUnit"/> objects representing the base experience levels.</param>
        /// <param name="initialPenalty">An unsigned integer representing the initial penalty to apply to the calculation.</param>
        /// <returns>A list of unsigned long integers where each value represents the calculated experience level for the corresponding
        /// enchantment item.</returns>
        private static ulong[] GetLevelList(this EnchantUnit[] xpList, uint initialPenalty)
        {
            ulong[] results = new ulong[xpList.Length];
            for (int index = 0; index < xpList.Length; index++)
            {
                EnchantUnit item = new(0, checked((uint)index + initialPenalty));
                item += xpList[index];
                results[index] = item.StepLevel;
            }
            return results;
        }

        /// <summary>
        /// Calculates the total experience level after applying a series of enchantment levels and an initial penalty.
        /// </summary>
        /// <param name="xpList">A collection of <see cref="EnchantUnit"/> objects representing the enchantment levels to be applied.</param>
        /// <param name="initialPenalty">The initial penalty to be applied to the experience level.</param>
        /// <returns>The total experience level after applying all enchantment levels and the initial penalty.</returns>
        private static ulong GetHistoryLevel(this EnchantUnit[] xpList, uint initialPenalty)
        {
            EnchantUnit item = new(0, initialPenalty);
            foreach (EnchantUnit level in xpList)
            {
                item += level;
            }
            return item.HistoryLevel;
        }
    }
}
