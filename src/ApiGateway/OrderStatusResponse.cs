namespace ApiGateway
{
    public sealed class OrderStatusResponse
    {
        public Guid CorrelationId { get; init; }
        public string OrderId { get; init; } = default!;
        public string State { get; init; } = default!;
        public DateTime CreatedAt { get; init; }
        public DateTime? UpdatedAt { get; init; }
    }
}
