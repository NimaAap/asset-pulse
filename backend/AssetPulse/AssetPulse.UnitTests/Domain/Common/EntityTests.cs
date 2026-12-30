using AssetPulse.Domain.Common;

namespace AssetPulse.UnitTests.Domain.Common
{
    [TestFixture]
    public class EntityTests
    {
        private sealed class TestEntity(Guid id) : Entity(id)
        {
        }

        private sealed class OtherEntity(Guid id) : Entity(id)
        {
        }

        [Test]
        public void Constructor_WithValidId_ShouldSetId()
        {
            var id = Guid.NewGuid();

            var entity = new TestEntity(id);

            Assert.That(entity.Id, Is.EqualTo(id));
        }

        [Test]
        public void Constructor_WithEmptyId_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(
                () => new TestEntity(Guid.Empty));
        }

        [Test]
        public void Equals_WithSameIdAndType_ShouldReturnTrue()
        {
            var id = Guid.NewGuid();

            var first = new TestEntity(id);
            var second = new TestEntity(id);

            Assert.That(first.Equals(second), Is.True);
            Assert.That(first.GetHashCode(),
                Is.EqualTo(second.GetHashCode()));
        }

        [Test]
        public void Equals_WithDifferentIds_ShouldReturnFalse()
        {
            var first = new TestEntity(Guid.NewGuid());
            var second = new TestEntity(Guid.NewGuid());

            Assert.That(first.Equals(second), Is.False);
        }

        [Test]
        public void Equals_WithSameIdButDifferentTypes_ShouldReturnFalse()
        {
            var id = Guid.NewGuid();

            var first = new TestEntity(id);
            var second = new OtherEntity(id);

            Assert.That(first.Equals(second), Is.False);
        }
    }
}
