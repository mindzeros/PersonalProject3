namespace Server
{
    public class Player
    {
        public const int MaxHealth = 100;
        public int PlayerId { get; private set; }
        public PositionPacket Position { get; private set; }
        public VisualPacket Visual { get; private set; }
        public PlayerHealthPacket HealthSystem { get; private set; }

        public Player(int id)
        {
            PlayerId = id;
            Position = new PositionPacket();
            Visual = new VisualPacket { PlayerId = id, IsIdle = true };
            HealthSystem = new PlayerHealthPacket { PlayerId = id, Health = MaxHealth };
        }

        public void SetPosition(float x, float y, float z)
        {
            Position.X = x;
            Position.Y = y;
            Position.Z = z;
        }

        public void TakeDamage(int amount)
        {
            HealthSystem.Health = (int)Math.Clamp((long)HealthSystem.Health - Math.Max(0, amount), 0L, MaxHealth);
        }

        public void TakeHeal(int amount)
        {
            HealthSystem.Health = (int)Math.Clamp((long)HealthSystem.Health + Math.Max(0, amount), 0L, MaxHealth);
        }
    }
}