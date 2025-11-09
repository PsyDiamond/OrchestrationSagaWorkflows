namespace Contracts
{
    public interface IPaymentAuthorized
    {
        Guid CorrelationId { get; }
        string? OrderId { get; }
    }
}
