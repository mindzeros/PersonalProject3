using Player;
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
    }
}
