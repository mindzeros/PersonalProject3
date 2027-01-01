namespace Server.Packet
{
    public class PlayerHealPacket
    {
        public int PlayerId { get; set; }
        public int Heal { get; set; }
    }
}
