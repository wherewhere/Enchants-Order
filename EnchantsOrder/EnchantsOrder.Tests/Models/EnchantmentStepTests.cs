using NUnit.Framework;

namespace EnchantsOrder.Models.Tests
{
    /// <summary>
    /// Tests the <see cref="EnchantmentStep"/> class.
    /// </summary>
    [TestFixture]
    public class EnchantmentStepTests
    {
        /// <summary>
        /// Tests the <see cref="EnchantmentStep.ToString"/> method.
        /// </summary>
        [Test]
        public void ToStringTest()
        {
            EnchantmentStep step = new EnchantmentStep(0);
            Assert.That(step.ToString(), Is.EqualTo("Step 0: "));

            step = new EnchantmentStep(1, new Enchantment("Test", 1, 2));
            Assert.That(step.ToString(), Is.EqualTo("Step 1: Test I"));

            step = new EnchantmentStep(2, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4));
            Assert.That(step.ToString(), Is.EqualTo("Step 2: Test1 I + Test2 III"));

            step = new EnchantmentStep(3, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6));
            Assert.That(step.ToString(), Is.EqualTo("Step 3: (Test1 I + Test2 III) + Test3 V"));

            step = new EnchantmentStep(4, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8));
            Assert.That(step.ToString(), Is.EqualTo("Step 4: (Test1 I + Test2 III) + (Test3 V + Test4 VII)"));

            step = new EnchantmentStep(5, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10));
            Assert.That(step.ToString(), Is.EqualTo("Step 5: ((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + Test5 IX"));

            step = new EnchantmentStep(6, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12));
            Assert.That(step.ToString(), Is.EqualTo("Step 6: ((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + (Test5 IX + Test6 XI)"));

            step = new EnchantmentStep(7, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14));
            Assert.That(step.ToString(), Is.EqualTo("Step 7: ((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + Test7 XIII)"));

            step = new EnchantmentStep(8, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14), new Enchantment("Test8", 15, 16));
            Assert.That(step.ToString(), Is.EqualTo("Step 8: ((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + (Test7 XIII + Test8 XV))"));

            step = new EnchantmentStep(9, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14), new Enchantment("Test8", 15, 16), new Enchantment("Test9", 17, 18));
            Assert.That(step.ToString(), Is.EqualTo("Step 9: (((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + (Test7 XIII + Test8 XV))) + Test9 XVII"));
        }

        /// <summary>
        /// Tests the <see cref="EnchantmentStep.ToExpression"/> method.
        /// </summary>
        [Test]
        public void ToExpressionTest()
        {
            EnchantmentStep step = new EnchantmentStep(0);
            Assert.That(step.ToExpression(), Is.EqualTo(string.Empty));

            step = new EnchantmentStep(1, new Enchantment("Test", 1, 2));
            Assert.That(step.ToExpression(), Is.EqualTo("Test I"));

            step = new EnchantmentStep(2, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4));
            Assert.That(step.ToExpression(), Is.EqualTo("Test1 I + Test2 III"));

            step = new EnchantmentStep(3, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6));
            Assert.That(step.ToExpression(), Is.EqualTo("(Test1 I + Test2 III) + Test3 V"));

            step = new EnchantmentStep(4, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8));
            Assert.That(step.ToExpression(), Is.EqualTo("(Test1 I + Test2 III) + (Test3 V + Test4 VII)"));

            step = new EnchantmentStep(5, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10));
            Assert.That(step.ToExpression(), Is.EqualTo("((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + Test5 IX"));

            step = new EnchantmentStep(6, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12));
            Assert.That(step.ToExpression(), Is.EqualTo("((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + (Test5 IX + Test6 XI)"));

            step = new EnchantmentStep(7, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14));
            Assert.That(step.ToExpression(), Is.EqualTo("((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + Test7 XIII)"));

            step = new EnchantmentStep(8, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14), new Enchantment("Test8", 15, 16));
            Assert.That(step.ToExpression(), Is.EqualTo("((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + (Test7 XIII + Test8 XV))"));

            step = new EnchantmentStep(9, new Enchantment("Test1", 1, 2), new Enchantment("Test2", 3, 4), new Enchantment("Test3", 5, 6), new Enchantment("Test4", 7, 8), new Enchantment("Test5", 9, 10), new Enchantment("Test6", 11, 12), new Enchantment("Test7", 13, 14), new Enchantment("Test8", 15, 16), new Enchantment("Test9", 17, 18));
            Assert.That(step.ToExpression(), Is.EqualTo("(((Test1 I + Test2 III) + (Test3 V + Test4 VII)) + ((Test5 IX + Test6 XI) + (Test7 XIII + Test8 XV))) + Test9 XVII"));
        }
    }
}
