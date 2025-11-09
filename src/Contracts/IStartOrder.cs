namespace Contracts;

public interface IStartOrder
{
    Guid CorrelationId { get; }
    string OrderId { get; }
    decimal Amount { get; }
    string Currency { get; }
}
