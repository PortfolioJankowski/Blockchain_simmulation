namespace BuildingBlocks.Model
{
    public class Block : IBlock
    {
        public Block(byte[] data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
            Nonce = 0;
            PreviousHash = new byte[] { 0x00 };
            Timestamp = DateTime.UtcNow;
        }

        public byte[] Data { get; }
        public byte[] Hash { get; set; }
        public int Nonce { get; set; }
        public byte[] PreviousHash { get; set; }
        public DateTime Timestamp { get; set; }

        public override string ToString()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(BitConverter.ToString(Hash).Replace("-", ""));
            sb.AppendLine(" : ");
            sb.AppendLine(BitConverter.ToString(PreviousHash).Replace("-", ""));
            sb.AppendLine(" : ");
            sb.AppendLine($"{Nonce} {Timestamp}");

            return sb.ToString();
        }
    }
}
