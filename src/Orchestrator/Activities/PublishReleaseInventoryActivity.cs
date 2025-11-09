using Contracts;
using MassTransit;

namespace Orchestrator.Activities
{
    public class PublishReleaseInventoryActivity : IStateMachineActivity<OrderSagaState, IInventoryFailed>
    {
        readonly ITopicProducer<ReleaseInventory> _producer;

        public PublishReleaseInventoryActivity(ITopicProducer<ReleaseInventory> producer)
        {
            _producer = producer;
        }

        public void Accept(StateMachineVisitor visitor)
        {
            
        }

        public async Task Execute(BehaviorContext<OrderSagaState, IInventoryFailed> ctx, IBehavior<OrderSagaState, IInventoryFailed> next)
        {
            await _producer.Produce(new { ctx.Saga.CorrelationId, ctx.Saga.OrderId });

            await next.Execute(ctx);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<OrderSagaState, IInventoryFailed, TException> context, IBehavior<OrderSagaState, IInventoryFailed> next) where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            
        }
    }
}
