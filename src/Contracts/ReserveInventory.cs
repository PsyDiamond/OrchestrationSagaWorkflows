namespace Contracts
{
    public record ReserveInventory
    {
        public Guid CorrelationId { get; set; }
        public string? OrderId { get; set; }
    }
}
