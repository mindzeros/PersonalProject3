using LiteNetLib;

namespace Server
{
    public interface IServerReciver<T>
    {
        public void OnRecv(NetPeer serverPeer, T data);
    }
}
