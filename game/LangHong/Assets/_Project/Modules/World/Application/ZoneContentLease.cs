using System;
using LangHong.World.Contracts;

namespace LangHong.World.Application
{
    public readonly struct ZoneContentLease : IEquatable<ZoneContentLease>
    {
        public ZoneContentLease(string token, ZoneId zoneId)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new ArgumentException("Zone lease token cannot be empty.", nameof(token));
            }

            Token = token;
            ZoneId = zoneId;
        }

        public string Token { get; }

        public ZoneId ZoneId { get; }

        public bool Equals(ZoneContentLease other)
        {
            return string.Equals(Token, other.Token, StringComparison.Ordinal) && ZoneId == other.ZoneId;
        }

        public override bool Equals(object obj)
        {
            return obj is ZoneContentLease other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return ((Token != null ? StringComparer.Ordinal.GetHashCode(Token) : 0) * 397) ^ ZoneId.GetHashCode();
            }
        }
    }
}
