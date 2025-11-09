using Contracts;
using MassTransit;

namespace Workers.Payment
{
    internal class PaymentConsumer(ILogger<PaymentConsumer> log, ITopicProducer<IPaymentAuthorized> producer) : IConsumer<AuthorizePayment>
    {
        public Task Consume(ConsumeContext<AuthorizePayment> context)
        {
            return producer.Produce(new { context.Message.CorrelationId, context.Message.OrderId });
        }
    }
}
