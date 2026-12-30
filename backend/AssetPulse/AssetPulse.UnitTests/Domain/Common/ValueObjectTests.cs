using AssetPulse.Domain.Common;

namespace AssetPulse.UnitTests.Domain.Common
{
    [TestFixture]
    public class ValueObjectTests
    {
        private sealed class TestValueObject(
            string name,
            int number) : ValueObject
        {
            protected override IEnumerable<object?> GetEqualityComponents()
            {
                yield return name;
                yield return number;
            }
        }

        [Test]
        public void Equals_WithSameValues_ShouldReturnTrue()
        {
            var first = new TestValueObject("Test", 10);
            var second = new TestValueObject("Test", 10);

            Assert.That(first.Equals(second), Is.True);
        }

        [Test]
        public void Equals_WithDifferentValues_ShouldReturnFalse()
        {
            var first = new TestValueObject("Test", 10);
            var second = new TestValueObject("Test", 20);

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void GetHashCode_WithSameValues_ShouldReturnSameHashCode()
        {
            var first = new TestValueObject("Test", 10);
            var second = new TestValueObject("Test", 10);

            Assert.That(first.GetHashCode(),
                Is.EqualTo(second.GetHashCode()));
        }
    }
}
