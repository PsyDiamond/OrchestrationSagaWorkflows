using Contracts;
using MassTransit;

namespace Orchestrator.Activities
{
    public class PublishSendEmailActivity : IStateMachineActivity<OrderSagaState, IPaymentAuthorized>
    {
        readonly ITopicProducer<SendEmail> _producer;

        public PublishSendEmailActivity(ITopicProducer<SendEmail> producer)
        {
            _producer = producer;
        }

        public void Accept(StateMachineVisitor visitor)
        {
            
        }

        public async Task Execute(BehaviorContext<OrderSagaState, IPaymentAuthorized> ctx, IBehavior<OrderSagaState, IPaymentAuthorized> next)
        {
            await _producer.Produce(new { CorrelationId = ctx.Saga.CorrelationId, OrderId = ctx.Saga.OrderId, Template = "OrderConfirmed" });

            await next.Execute(ctx);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<OrderSagaState, IPaymentAuthorized, TException> context, IBehavior<OrderSagaState, IPaymentAuthorized> next) where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            
        }
    }
}
