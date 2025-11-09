namespace Contracts
{
    public interface IInventoryFailed
    {
        Guid CorrelationId { get; }
        string? OrderId { get; }
        string? Reason { get; }
    }
}
