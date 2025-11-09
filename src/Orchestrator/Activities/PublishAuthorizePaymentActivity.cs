using Contracts;
using MassTransit;

namespace Orchestrator.Activities
{
    public class PublishAuthorizePaymentActivity : IStateMachineActivity<OrderSagaState, IInventoryReserved>
    {
        readonly ITopicProducer<AuthorizePayment> _producer;

        public PublishAuthorizePaymentActivity(ITopicProducer<AuthorizePayment> producer)
        {
            _producer = producer;
        }

        public void Accept(StateMachineVisitor visitor)
        {
            throw new NotImplementedException();
        }

        public async Task Execute(BehaviorContext<OrderSagaState, IInventoryReserved> ctx, IBehavior<OrderSagaState, IInventoryReserved> next)
        {
            await _producer.Produce(new AuthorizePayment
            {
                CorrelationId = ctx.Saga.CorrelationId,
                OrderId = ctx.Saga.OrderId,
                Amount = ctx.Saga.Amount,
                Currency = ctx.Saga.Currency
            });

            await next.Execute(ctx);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<OrderSagaState, IInventoryReserved, TException> context, 
            IBehavior<OrderSagaState, IInventoryReserved> next) where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }
}
