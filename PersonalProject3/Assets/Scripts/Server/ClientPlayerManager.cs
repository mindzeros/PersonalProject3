using Player;
using Server.Packet;
using System.Collections.Generic;
using UnityEngine;

namespace Server
{
    public class ClientPlayerManager : MonoBehaviour
    {
        private readonly Dictionary<int, PlayerController> _players = new();
        public IReadOnlyDictionary<int, PlayerController> PlayerDict => _players;

        public void AddPlayer(int playerId, PlayerController player)
        {
            _players.Add(playerId, player);
        }

        public void RemovePlayer(int playerId)
        {
            if (_players.TryGetValue(playerId, out var player))
            {
                Destroy(player.gameObject);
                _players.Remove(playerId);
            }
        }

        public void UpdatePosition(PositionPacket packet)
        {
            if (!_players.TryGetValue(packet.PlayerId, out var player))
                return;

            player.transform.position =
                new Vector3(packet.X, packet.Y, packet.Z);
        }
    }
}
