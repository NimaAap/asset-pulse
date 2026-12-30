namespace AssetPulse.Domain.Common
{
    public abstract class Entity : IEquatable<Entity>
    {
        public Guid Id { get; private set; }

        protected Entity(Guid id)
        {
            if (id == Guid.Empty)
                throw new ArgumentException(
                    "Entity ID cannot be empty.", nameof(id));

            Id = id;
        }

        public bool Equals(Entity? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return GetType() == other.GetType()
                && Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            return obj is Entity entity && Equals(entity);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GetType(), Id);
        }

        public static bool operator ==(Entity? left, Entity? right)
        {
            return object.Equals(left, right);
        }

        public static bool operator !=(Entity? left, Entity? right)
        {
            return !object.Equals(left, right);
        }
    }
}
