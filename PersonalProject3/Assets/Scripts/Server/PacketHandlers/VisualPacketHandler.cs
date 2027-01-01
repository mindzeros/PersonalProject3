using LiteNetLib;
using Server.Packet;

namespace Server
{
    public class VisualPacketHandler : IServerReciver<VisualPacket>
    {
        private readonly ClientPlayerManager _players;

        public VisualPacketHandler(ClientPlayerManager players)
        {
            _players = players;
        }

        public void OnRecv(NetPeer serverPeer, VisualPacket data)
        {
            if (_players.PlayerDict.TryGetValue(data.PlayerId, out var player))
                player.ApplyVisualState(data);
        }
    }
}
