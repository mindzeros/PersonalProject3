using LiteNetLib;

namespace Server
{
    public class PacketBroadcaster
    {
        private GameServer _gameServer;

        public PacketBroadcaster(GameServer gameServer)
        {
            _gameServer = gameServer;
        }

        public void Broadcast<T>(NetPeer sender, T packet, PacketId packetId, DeliveryMethod method)
        {
            foreach (var session in _gameServer.Sessions.Values)
            {
                if (session.Client == sender)
                    continue;

                PacketSender.Send(session.Client, packet, packetId, method);
            }
        }
    }
}