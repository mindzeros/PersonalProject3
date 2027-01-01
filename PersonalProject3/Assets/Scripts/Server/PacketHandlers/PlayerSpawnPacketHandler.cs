using LiteNetLib;
using Player;
using Server.Packet;
using UnityEngine;
using UI;

namespace Server
{
    public class PlayerSpawnPacketHandler : IServerReciver<PlayerSpawnPacket>
    {
        private Client _client;
        private ClientPlayerManager _playerDict;

        public PlayerSpawnPacketHandler(ClientPlayerManager playerDict, Client client)
        {
            _client = client;
            _playerDict = playerDict;
        }

        public void OnRecv(NetPeer serverPeer, PlayerSpawnPacket data)
        {
            if (_playerDict.PlayerDict.TryGetValue(data.PlayerId, out _))
                return;

            PlayerController player = GameObject.Instantiate(_client.PlayerPrefab, new Vector3(data.X, data.Y, data.Z), Quaternion.identity).GetComponent<PlayerController>();
            player.HealthCompo.UseServerHealth();
            player.InitializeIdentity(data.PlayerId, data.IsLocalPlayer);
            foreach (AgentHealthBarUI bar in player.GetComponentsInChildren<AgentHealthBarUI>(true))
                bar.Bind(player.HealthCompo);
            _playerDict.AddPlayer(data.PlayerId, player);
        }
    }
}
