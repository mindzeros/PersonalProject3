using LiteNetLib;
using Server.Packet;
using UnityEngine;

namespace Server
{
    public static class PlayerPositionSender
    {
        public static void Send(NetPeer peer, int playerId, Vector3 position)
        {
            if (peer == null || peer.ConnectionState != ConnectionState.Connected || playerId < 0)
                return;

            PacketSender.Send(peer, new PositionPacket
            {
                PlayerId = playerId,
                X = position.x,
                Y = position.y,
                Z = position.z
            }, PacketId.Position, DeliveryMethod.Unreliable);
        }
    }
}
