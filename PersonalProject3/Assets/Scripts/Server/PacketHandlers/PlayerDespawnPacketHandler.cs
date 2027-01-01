using LiteNetLib;
using Server.Packet;

namespace Server
{
    public class PlayerDespawnPacketHandler : IServerReciver<PlayerDespawnPacket>
    {
        private ClientPlayerManager _playerDict;

        public PlayerDespawnPacketHandler(ClientPlayerManager playerDict)
        {
            _playerDict = playerDict;
        }

        public void OnRecv(NetPeer serverPeer, PlayerDespawnPacket data)
        {
            if (!_playerDict.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            _playerDict.RemovePlayer(data.PlayerId);
        }
    }
}
