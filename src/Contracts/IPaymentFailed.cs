namespace Contracts
{
    public interface IPaymentFailed
    {
        Guid CorrelationId { get; }
        string? OrderId { get; }
        string? Reason { get; }
    }
}
