namespace Contracts
{
    public record SendEmail
    {
        public Guid CorrelationId { get; set; }
        public string? OrderId { get; set; }
        public string? Template { get; set; }
    }
}
