using LiteNetLib;
using Server.Packet;

namespace Server
{
    public class PlayerHealthPacketHandler : IServerReciver<PlayerHealthPacket>
    {
        private ClientPlayerManager _playerDict;

        public PlayerHealthPacketHandler(ClientPlayerManager playerDict)
        {
            _playerDict = playerDict;
        }

        public void OnRecv(NetPeer serverPeer, PlayerHealthPacket data)
        {
            if (!_playerDict.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            target?.HealthCompo.ApplyHealth(data.Health);
        }
    }
}
