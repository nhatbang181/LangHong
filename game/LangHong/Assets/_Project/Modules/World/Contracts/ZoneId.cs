using System;

namespace LangHong.World.Contracts
{
    public readonly struct ZoneId : IEquatable<ZoneId>
    {
        public ZoneId(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Zone ID cannot be empty.", nameof(value));
            }

            Value = value;
        }

        public string Value { get; }

        public bool Equals(ZoneId other)
        {
            return string.Equals(Value, other.Value, StringComparison.Ordinal);
        }

        public override bool Equals(object obj)
        {
            return obj is ZoneId other && Equals(other);
        }

        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        }

        public override string ToString()
        {
            return Value ?? string.Empty;
        }

        public static bool operator ==(ZoneId left, ZoneId right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ZoneId left, ZoneId right)
        {
            return !left.Equals(right);
        }
    }
}
