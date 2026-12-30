namespace AssetPulse.Domain.Common
{
    public abstract class ValueObject
    {
        protected abstract IEnumerable<object?> GetEqualityComponents();

        public bool Equals(ValueObject? other)
        {
            if (other is null)
                return false;

            if (ReferenceEquals(this, other))
                return true;

            return GetType() == other.GetType()
                && GetEqualityComponents()
                    .SequenceEqual(other.GetEqualityComponents());
        }

        public override bool Equals(object? obj)
        {
            return obj is ValueObject valueObject
                && Equals(valueObject);
        }

        public override int GetHashCode()
        {
            var hash = new HashCode();

            hash.Add(GetType());

            foreach (var component in GetEqualityComponents())
            {
                hash.Add(component);
            }

            return hash.ToHashCode();
        }

        public static bool operator ==(
            ValueObject? left, ValueObject? right)
        {
            return object.Equals(left, right);
        }

        public static bool operator !=(
            ValueObject? left, ValueObject? right)
        {
            return !object.Equals(left, right);
        }
    }
}
