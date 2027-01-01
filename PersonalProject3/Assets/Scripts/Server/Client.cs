using LiteNetLib;
using Server.Packet;
using System;
using UnityEngine;

namespace Server
{
    public class Client : MonoBehaviour
    {
        private readonly PacketDispatcher _dispatcher = new PacketDispatcher();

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

            ClientPacketRoutes.Register(_dispatcher, playerManager, this, id => MyPlayerId = id);

            Listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    if (!_dispatcher.Dispatch(peer, reader))
                        Debug.LogWarning("등록되지 않은 패킷을 받았습니다.");
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
                finally
                {
                    reader.Recycle();
                }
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
            NetManager.Connect("127.0.0.1", 9050, "SomeConnectionKey");
        }

        private void Update() => NetManager.PollEvents();

        private void OnDestroy() => NetManager?.Stop();
    }
}
