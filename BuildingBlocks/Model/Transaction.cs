namespace BuildingBlocks.Model
{
    public class Transaction : ITransaction
    {
        public Guid Id { get; }
        public byte[] Data { get; }
        public Transaction(byte[] data)
        {
            Id = Guid.NewGuid();
            Data = data;
        }
    }
}