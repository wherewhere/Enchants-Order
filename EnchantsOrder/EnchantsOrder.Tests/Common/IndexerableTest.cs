using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace EnchantsOrder.Common.Tests
{
    /// <summary>
    /// Tests the <see cref="Indexerable"/> class.
    /// </summary>
    [TestFixture]
    public class IndexerableTest
    {
        /// <summary>
        /// Tests the <see cref="Indexerable.MinIndex"/> method.
        /// </summary>
        [Test]
        public void MinIndexTest()
        {
            // Minimum at different positions
            Assert.That(((uint[])[1, 2, 3]).MinIndex(), Is.EqualTo(0));
            Assert.That(((uint[])[3, 1, 2]).MinIndex(), Is.EqualTo(1));
            Assert.That(((uint[])[3, 2, 1]).MinIndex(), Is.EqualTo(2));

            // Duplicate minimum values (first occurrence)
            Assert.That(((uint[])[1, 1, 2]).MinIndex(), Is.EqualTo(0));
            Assert.That(((uint[])[2, 1, 1]).MinIndex(), Is.EqualTo(1));
            Assert.That(((uint[])[1, 1, 1]).MinIndex(), Is.EqualTo(0));

            // Single element
            Assert.That(((uint[])[42]).MinIndex(), Is.EqualTo(0));

            // Integer boundaries
            Assert.That(((uint[])[uint.MaxValue, uint.MinValue, 0]).MinIndex(), Is.EqualTo(1));

            // List<T> implementation
            Assert.That(((List<uint>)[3, 1, 2]).MinIndex(), Is.EqualTo(1));

            // Other IList<T> implementation
            Assert.That(((Collection<uint>)[3, 1, 2]).MinIndex(), Is.EqualTo(1));

            // Empty sequence
            Assert.Throws<InvalidOperationException>(() => Array.Empty<uint>().MinIndex());

            Assert.Throws<InvalidOperationException>(() => new List<uint>().MinIndex());

            // Null sequence
            Assert.Throws<ArgumentNullException>(() => Indexerable.MinIndex(null!));
        }
    }
}
