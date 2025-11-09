namespace Contracts
{
    public interface IInventoryReserved
    {
        Guid CorrelationId { get; }
        string? OrderId { get; }
    }
}
