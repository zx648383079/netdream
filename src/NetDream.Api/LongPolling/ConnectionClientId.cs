using System;
using System.Diagnostics.CodeAnalysis;

namespace NetDream.Api.LongPolling
{
    public readonly struct ConnectionClientId(ConnectionAuthType type, int id) : IEquatable<ConnectionClientId>
    {
        public readonly ConnectionAuthType Type => type;
        public readonly int Id => id;

        public ConnectionClientId(ConnectionClient client)
            : this(client.AuthType, client.AuthId)
        {
                    
        }

        public bool Equals(ConnectionClientId other)
        {
            return other.Type == Type && other.Id == id;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is ConnectionClientId o)
            {
                return Equals(o);
            }
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Type, Id);
        }

        public override string ToString()
        {
            return $"[{Type}]{Id}";
        }
    }
}
