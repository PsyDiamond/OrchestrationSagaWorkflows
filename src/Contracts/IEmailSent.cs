namespace Contracts
{
    public interface IEmailSent
    {
        Guid CorrelationId { get; }
        string OrderId { get; }
    }
}
