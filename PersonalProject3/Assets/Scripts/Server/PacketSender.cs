using LiteNetLib;
using LiteNetLib.Utils;
using Server.Packet;

namespace Server
{

    public static class PacketSender
    {
        public static void Send<T>(
            NetPeer peer,
            T packet,
            PacketId packetId,
            DeliveryMethod mode)
        {
            NetDataWriter writer = new NetDataWriter();

            writer.Put((byte)packetId);

            switch (packetId)
            {
                case PacketId.Position:
                    {
                        if (packet is not PositionPacket data)
                            return;

                        writer.Put(data.PlayerId);
                        writer.Put(data.X);
                        writer.Put(data.Y);
                        writer.Put(data.Z);
                        break;
                    }

                case PacketId.PlayerSpawn:
                    {
                        if (packet is not PlayerSpawnPacket data)
                            return;

                        writer.Put(data.PlayerId);
                        writer.Put(data.X);
                        writer.Put(data.Y);
                        writer.Put(data.Z);
                        writer.Put(data.IsLocalPlayer);
                        break;
                    }

                case PacketId.PlayerDespawn:
                    {
                        if (packet is not PlayerDespawnPacket data)
                            return;

                        writer.Put(data.PlayerId);
                        break;
                    }
            }

            peer.Send(writer, mode);
        }
    }

}