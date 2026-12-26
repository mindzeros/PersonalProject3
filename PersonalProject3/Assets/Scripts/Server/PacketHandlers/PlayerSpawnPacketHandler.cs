using LiteNetLib;
using Player;
using Server.Packet;
using UnityEngine;

namespace Server
{
    public class PlayerSpawnPacketHandler : IServerReciver<PlayerSpawnPacket>
    {
        private DummyClient _client;
        private ClientPlayerManager _playerDict;

        public PlayerSpawnPacketHandler(ClientPlayerManager playerDict, DummyClient client)
        {
            _client = client;
            _playerDict = playerDict;
        }

        public void OnRecv(NetPeer serverPeer, PlayerSpawnPacket data)
        {
            if (_playerDict.PlayerDict.TryGetValue(data.PlayerId, out _))
                return;

            PlayerController player = GameObject.Instantiate(_client.PlayerPrefab, new Vector3(data.X, data.Y, data.Z), Quaternion.identity).GetComponent<PlayerController>();
            player.SetLocalPlayer(data.IsLocalPlayer);
            _playerDict.AddPlayer(data.PlayerId, player);
        }
    }
}
