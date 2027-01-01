using LiteNetLib;
using Server.Packet;
using UnityEngine;

namespace Server
{
    public class PositionPacketHandler : IServerReciver<PositionPacket>
    {
        private ClientPlayerManager _playerManager;

        public PositionPacketHandler(ClientPlayerManager playerManager)
        {
            _playerManager = playerManager;
        }

        public void OnRecv(NetPeer serverPeer, PositionPacket data)
        {
            if (!_playerManager.PlayerDict.TryGetValue(data.PlayerId, out var target))
                return;

            if (target.IsLocalPlayer) return;
            target.transform.position = new Vector3(data.X, data.Y, data.Z);
        }
    }
}
