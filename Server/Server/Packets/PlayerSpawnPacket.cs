namespace Server.Packet
{
    public class PlayerSpawnPacket
    {
        public int PlayerId { get; set; }
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public bool IsLocalPlayer { get; set; }
    }
}
