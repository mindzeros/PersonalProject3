namespace Server.Packet
{
    public class PlayerDamagePacket
    {
        public int PlayerId { get; set; }
        public int Damage { get; set; }
    }
}
