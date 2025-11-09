namespace Contracts
{
    public record ReleaseInventory
    {
        Guid CorrelationId { get; }
        string? OrderId { get; }
    }
}
