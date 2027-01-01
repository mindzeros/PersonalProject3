using LiteNetLib;
using LiteNetLib.Utils;

namespace Server
{
    public static class PacketSender
    {
        public static void Send<T>(NetPeer peer, T packet, PacketId packetId, DeliveryMethod mode)
        {
            NetDataWriter writer = new NetDataWriter();
            writer.Put((byte)packetId);
            PacketCodecs.Write(packetId, writer, packet);
            peer.Send(writer, mode);
        }
    }
}