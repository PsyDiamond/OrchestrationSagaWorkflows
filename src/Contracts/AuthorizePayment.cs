namespace Contracts
{
    public record AuthorizePayment
    {
        public Guid CorrelationId { get; set; }
        public string? OrderId { get; set; }
        public decimal Amount { get; set; }
        public string? Currency { get; set; }
    }
}
