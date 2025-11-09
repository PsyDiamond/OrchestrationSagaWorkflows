using Automatonymous;
using Contracts;
using MassTransit;
using static Confluent.Kafka.ConfigPropertyNames;

namespace Orchestrator.Activities
{
    public class PublishReserveInventoryActivity : IStateMachineActivity<OrderSagaState, IStartOrder>
    {
        readonly ITopicProducer<ReserveInventory> _producer;

        public PublishReserveInventoryActivity(ITopicProducer<ReserveInventory> producer)
        {
            _producer = producer;
        }

        public void Accept(StateMachineVisitor visitor)
        {
            throw new NotImplementedException();
        }

        public async Task Execute(BehaviorContext<OrderSagaState, IStartOrder> context, IBehavior<OrderSagaState, IStartOrder> next)
        {
            await _producer.Produce(new ReserveInventory { CorrelationId = context.Saga.CorrelationId, OrderId = context.Saga.OrderId });
            await next.Execute(context);
        }

        public Task Faulted<TException>(BehaviorExceptionContext<OrderSagaState, IStartOrder, TException> context, IBehavior<OrderSagaState, IStartOrder> next) where TException : Exception
        {
            return next.Faulted(context);
        }

        public void Probe(ProbeContext context)
        {
            throw new NotImplementedException();
        }
    }
}
