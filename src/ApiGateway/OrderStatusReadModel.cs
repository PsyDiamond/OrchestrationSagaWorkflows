namespace ApiGateway
{
    public class OrderStatusReadModel
    {
        public Guid CorrelationId { get; set; }
        public string OrderId { get; set; } = default!;
        public string CurrentState { get; set; } = default!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
