namespace Server.Packet
{
    public enum PacketId : byte
    {
        Chat = 0,
        Position = 1,
        PlayerSpawn = 2,
        PlayerDespawn = 3,
        PlayerHealth = 4,
        Visual = 5,
        PlayerDamage = 6,
        PlayerHeal = 7
    }
}
