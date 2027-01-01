using LiteNetLib.Utils;
using System;
using System.Collections.Generic;
using Server.Packet;

namespace Server
{
    public static class PacketCodecs
    {
        private interface ICodec
        {
            object Read(NetDataReader reader);
            void Write(NetDataWriter writer, object packet);
        }

        private sealed class Codec<T> : ICodec
        {
            private readonly Func<NetDataReader, T> _read;
            private readonly Action<NetDataWriter, T> _write;

            public Codec(Func<NetDataReader, T> read, Action<NetDataWriter, T> write)
            {
                _read = read;
                _write = write;
            }

            public object Read(NetDataReader reader) => _read(reader);

            public void Write(NetDataWriter writer, object packet)
            {
                if (!(packet is T value))
                    throw new ArgumentException($"Expected {typeof(T).Name}", nameof(packet));
                _write(writer, value);
            }
        }

        private static readonly Dictionary<PacketId, ICodec> Codecs =
            new Dictionary<PacketId, ICodec>
            {
                [PacketId.Position] = new Codec<PositionPacket>(
                    r => new PositionPacket
                    {
                        PlayerId = r.GetInt(),
                        X = r.GetFloat(),
                        Y = r.GetFloat(),
                        Z = r.GetFloat()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.X);
                        w.Put(p.Y);
                        w.Put(p.Z);
                    }),
                [PacketId.Visual] = new Codec<VisualPacket>(
                    r => new VisualPacket
                    {
                        PlayerId = r.GetInt(),
                        FaceLeft = r.GetBool(),
                        VisualAngle = r.GetFloat(),
                        IsIdle = r.GetBool(),
                        IsRun = r.GetBool(),
                        IsGround = r.GetBool(),
                        VelocityY = r.GetFloat(),
                        WeaponVisualId = r.GetInt()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.FaceLeft);
                        w.Put(p.VisualAngle);
                        w.Put(p.IsIdle);
                        w.Put(p.IsRun);
                        w.Put(p.IsGround);
                        w.Put(p.VelocityY);
                        w.Put(p.WeaponVisualId);
                    }),
                [PacketId.PlayerSpawn] = new Codec<PlayerSpawnPacket>(
                    r => new PlayerSpawnPacket
                    {
                        PlayerId = r.GetInt(),
                        X = r.GetFloat(),
                        Y = r.GetFloat(),
                        Z = r.GetFloat(),
                        IsLocalPlayer = r.GetBool()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.X);
                        w.Put(p.Y);
                        w.Put(p.Z);
                        w.Put(p.IsLocalPlayer);
                    }),
                [PacketId.PlayerDespawn] = new Codec<PlayerDespawnPacket>(
                    r => new PlayerDespawnPacket
                    {
                        PlayerId = r.GetInt()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                    }),
                [PacketId.PlayerDamage] = new Codec<PlayerDamagePacket>(
                    r => new PlayerDamagePacket
                    {
                        PlayerId = r.GetInt(),
                        Damage = r.GetInt()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.Damage);
                    }),
                [PacketId.PlayerHeal] = new Codec<PlayerHealPacket>(
                    r => new PlayerHealPacket
                    {
                        PlayerId = r.GetInt(),
                        Heal = r.GetInt()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.Heal);
                    }),
                [PacketId.PlayerHealth] = new Codec<PlayerHealthPacket>(
                    r => new PlayerHealthPacket
                    {
                        PlayerId = r.GetInt(),
                        Health = r.GetInt()
                    },
                    (w, p) =>
                    {
                        w.Put(p.PlayerId);
                        w.Put(p.Health);
                    }),
            };

        public static T Read<T>(PacketId id, NetDataReader reader) =>
            (T)Codecs[id].Read(reader);

        public static void Write<T>(PacketId id, NetDataWriter writer, T packet) =>
            Codecs[id].Write(writer, packet);
    }
}
