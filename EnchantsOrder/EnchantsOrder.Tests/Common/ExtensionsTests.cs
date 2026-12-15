using NUnit.Framework;

namespace EnchantsOrder.Common.Tests
{
    /// <summary>
    /// Tests the <see cref="Extensions"/> class.
    /// </summary>
    [TestFixture]
    public class ExtensionsTests
    {
        /// <summary>
        /// Tests the <see cref="Extensions.GetRomanNumber"/> method.
        /// </summary>
        [Test]
        public void GetRomanNumberTest()
        {
            string[] strings = ["I", "II", "III", "IV", "V", "VI", "VII", "VIII", "IX", "X"];
            for (uint i = 1; i <= 10; i++)
            {
                Assert.That(i.GetRomanNumber(), Is.EqualTo(strings[i - 1]));
            }
            Assert.That(1234u.GetRomanNumber(), Is.EqualTo("MCCXXXIV"));
        }

        /// <summary>
        /// Tests the <see cref="Extensions.PenaltyToLevel"/> method.
        /// </summary>
        [Test]
        public void PenaltyToLevelTest()
        {
            uint[] expect = [0, 1, 3, 7, 15, 31, 63, 127, 255, 511, 1023];
            for (uint i = 0; i <= 10; i++)
            {
                Assert.That(Extensions.PenaltyToLevel(i), Is.EqualTo(expect[i]));
            }
        }

        /// <summary>
        /// Tests the <see cref="Extensions.LevelToExperience"/> method.
        /// </summary>
        [TestCase(160ul, 10ul)]
        [TestCase(550ul, 20ul)]
        [TestCase(2920ul, 40ul)]
        [TestCase(18020ul, 80ul)]
        [TestCase(657220ul, 400ul)]
        [TestCase(161027220ul, 6000ul)]
        [TestCase(448377220ul, 10000ul)]
        public void LevelToExperienceTest(ulong xp, ulong level) => Assert.That(Extensions.LevelToExperience(level), Is.EqualTo(xp));
    }
}
