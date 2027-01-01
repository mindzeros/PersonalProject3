using LiteNetLib;
using LiteNetLib.Utils;
using Server.Packet;

namespace Server
{
    public static class PacketSender
    {
        public static void Send<T>(NetPeer peer, T packet, PacketId packetId, DeliveryMethod mode)
        {
            NetDataWriter writer = new NetDataWriter();
            writer.Put((byte)packetId);
            PacketCodecs.Write(packetId, writer, packet);
            bool isHealthMessage = packetId == PacketId.PlayerHealth ||
                                   packetId == PacketId.PlayerDamage || packetId == PacketId.PlayerHeal;
            peer.Send(writer, isHealthMessage ? DeliveryMethod.ReliableOrdered : mode);
        }
    }
}
