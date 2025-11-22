namespace BuildingBlocks.Model;

public interface ITransaction
{
    Guid Id { get; }
    byte[] Data { get; }
}
