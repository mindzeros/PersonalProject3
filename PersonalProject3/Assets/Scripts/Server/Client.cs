using LiteNetLib;
using Server.Packet;
using UnityEngine;

namespace Server
{
    public class Client : MonoBehaviour
    {
        private PositionPacketHandler _positionHandler;
        private PlayerSpawnPacketHandler _playerSpawnHandler;
        private PlayerDespawnPacketHandler _playerDespawnHandler;

        [SerializeField] private ClientPlayerManager playerManager;

        public int MyPlayerId { get; private set; } = -1;
        public NetManager NetManager { get; private set; }
        public EventBasedNetListener Listener { get; private set; }
        public NetPeer ServerPeer { get; private set; }

        [field: SerializeField] public GameObject PlayerPrefab { get; private set; }

        private void Awake()
        {
            Listener = new EventBasedNetListener();
            NetManager = new NetManager(Listener);
            _positionHandler = new PositionPacketHandler(playerManager);
            _playerSpawnHandler = new PlayerSpawnPacketHandler(playerManager, this);
            _playerDespawnHandler = new PlayerDespawnPacketHandler(playerManager);

            Listener.NetworkReceiveEvent += (fromPeer, dataReader, channel, deliveryMethod) =>
                {
                    PacketId packetId = (PacketId)dataReader.GetByte();

                    switch (packetId)
                    {
                        case PacketId.Position:
                            {
                                PositionPacket packet = new PositionPacket
                                {
                                    PlayerId = dataReader.GetInt(),
                                    X = dataReader.GetFloat(),
                                    Y = dataReader.GetFloat(),
                                    Z = dataReader.GetFloat()
                                };

                                _positionHandler.OnRecv(fromPeer, packet);
                                break;
                            }
                        case PacketId.PlayerSpawn:
                            {
                                PlayerSpawnPacket packet = new PlayerSpawnPacket
                                {
                                    PlayerId = dataReader.GetInt(),
                                    X = dataReader.GetFloat(),
                                    Y = dataReader.GetFloat(),
                                    Z = dataReader.GetFloat(),
                                    IsLocalPlayer = dataReader.GetBool()
                                };

                                if (packet.IsLocalPlayer)
                                    MyPlayerId = packet.PlayerId;

                                _playerSpawnHandler.OnRecv(fromPeer, packet);
                                break;
                            }
                        case PacketId.PlayerDespawn:
                            {
                                PlayerDespawnPacket packet = new PlayerDespawnPacket
                                {
                                    PlayerId = dataReader.GetInt()
                                };

                                _playerDespawnHandler.OnRecv(fromPeer, packet);
                                break;
                            }                                
                    }

                    dataReader.Recycle();
                };

            Listener.PeerConnectedEvent += peer =>
            {
                ServerPeer = peer;
                Debug.Log("서버 접속 성공");
            };

            Listener.PeerDisconnectedEvent += (peer, info) =>
            {
                if (ServerPeer == peer)
                {
                    ServerPeer = null;
                    MyPlayerId = -1;
                }
                Debug.Log("서버 연결 종료");
            };
        }

        private void Start()
        {
            NetManager.Start();
            Connect();
        }

        private void Connect()
        {
            NetManager.Connect("127.0.0.1", 9050, "SomeConnectionKey");
        }

        private void Update()
        {
            NetManager.PollEvents();
        }

        private void OnDestroy()
        {
            NetManager?.Stop();
        }
    }
}
