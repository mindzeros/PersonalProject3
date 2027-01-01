namespace Server.Packet
{
    public class PlayerHealthPacket
    {
        public int PlayerId { get; set; }
        public int Health { get; set; }
    }
}
