namespace ApiGateway
{
    public sealed class StartOrderRequest
    {
        public string OrderId { get; init; } = default!;
        public decimal Amount { get; init; }
        public string Currency { get; init; } = "USD";
    }
}
