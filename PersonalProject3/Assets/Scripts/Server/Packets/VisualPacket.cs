namespace Server.Packet
{
    public class VisualPacket
    {
        public int PlayerId { get; set; }
        public bool FaceLeft { get; set; }
        public float VisualAngle { get; set; }
        public bool IsIdle { get; set; }
        public bool IsRun { get; set; }
        public bool IsGround { get; set; }
        public float VelocityY { get; set; }
        public int WeaponVisualId { get; set; } = -1;
    }
}
