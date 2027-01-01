using LiteNetLib;
using LiteNetLib.Utils;
using System;
using System.Collections.Generic;
using Server.Packet;
namespace Server
{
    public sealed class PacketDispatcher
    {
        private readonly Dictionary<PacketId, Action<NetPeer, NetDataReader>> _handlers =
            new Dictionary<PacketId, Action<NetPeer, NetDataReader>>();

        public void Register<T>(PacketId id, Action<NetPeer, T> handler)
        {
            _handlers.Add(id, (peer, reader) => handler(peer, PacketCodecs.Read<T>(id, reader)));
        }

        public bool Dispatch(NetPeer peer, NetDataReader reader)
        {
            PacketId id = (PacketId)reader.GetByte();
            if (!_handlers.TryGetValue(id, out var handler))
                return false;

            handler(peer, reader);
            return true;
        }
    }
}
