namespace ClientApp.Protocols
{
    public struct PacketHeader
    {
        public OpCode CommandId;
        public int BodyLength;
        public const int HEADER_SIZE = 6;
    }
}
