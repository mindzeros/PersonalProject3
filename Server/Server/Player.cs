namespace Server
{
    public class Player
    {
        public int PlayerId { get; private set; }
        public PositionPacket Position { get; private set; }

        public Player(int id)
        {
            PlayerId = id;
            Position = new PositionPacket();
        }

        public void SetPosition(float x, float y, float z)
        {
            Position.X = x;
            Position.Z = z;
            Position.Y = y;
        }
    }
}
