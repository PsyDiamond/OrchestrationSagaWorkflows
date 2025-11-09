using Contracts;
using MassTransit;
using Orchestrator.Activities;

namespace Orchestrator
{
    public class OrderStateMachine : MassTransitStateMachine<OrderSagaState>
    {
        public State Reserved { get; private set; } = default!;
        public State Paid { get; private set; } = default!;
        public State Emailed { get; private set; } = default!;
        public State Failed { get; private set; } = default!;

        public Event<IStartOrder> Start { get; private set; } = default!;
        public Event<IInventoryReserved> InvOk { get; private set; } = default!;
        public Event<IInventoryFailed> InvFail { get; private set; } = default!;
        public Event<IPaymentAuthorized> PayOk { get; private set; } = default!;
        public Event<IPaymentFailed> PayFail { get; private set; } = default!;
        public Event<IEmailSent> MailOk { get; private set; } = default!;

        //public Schedule<OrderSagaState, Expired> StepTimeout { get; private set; } = default!;
        //public record Expired(Guid CorrelationId);

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            Event(() => Start, x =>
            {
                x.CorrelateById(m => m.Message.CorrelationId);
                x.InsertOnInitial = true;
                x.SetSagaFactory(ctx => new OrderSagaState
                {
                    CorrelationId = ctx.Message.CorrelationId,
                    OrderId = ctx.Message.OrderId,
                    Amount = ctx.Message.Amount,
                    Currency = ctx.Message.Currency,
                    CreatedAt = DateTime.UtcNow
                });
            });

            /*Schedule(() => StepTimeout, x => x.StepTimeoutTokenId, s =>
            {
                s.Delay = TimeSpan.FromSeconds(30);
                s.Received = e => e.CorrelateById(m => m.Message.CorrelationId);
            });*/

            Initially(
                When(Start)
                    .Then(ctx =>
                    {
                        ctx.Saga.UpdatedAt = DateTime.UtcNow;
                    }
                    )
                    .Activity(x => x.OfType<PublishReserveInventoryActivity>())
                    //.Schedule(StepTimeout, ctx => new Expired(ctx.Saga.CorrelationId))
                    .TransitionTo(Reserved)
            );

            During(Reserved,
                When(InvOk)
                    .Then(ctx => { 
                        ctx.Saga.InventoryReserved = true; 
                        ctx.Saga.UpdatedAt = DateTime.UtcNow; })
                    .Activity(x => x.OfType<PublishAuthorizePaymentActivity>())
                    //.Schedule(StepTimeout, ctx => new Expired(ctx.Saga.CorrelationId))
                    .TransitionTo(Paid),

                When(InvFail)
                .ThenAsync(async ctx =>
                {
                    await ctx.Publish<ReleaseInventory>(new { ctx.Saga.CorrelationId, ctx.Saga.OrderId });
                }).TransitionTo(Failed)

                /*When(StepTimeout.Received)
                    .ThenAsync(async ctx => {
                        await ctx.Publish<ReleaseInventory>(new { ctx.Saga.CorrelationId, ctx.Saga.OrderId }); })
                    .TransitionTo(Failed)*/
            );

            During(Paid,
                When(PayOk)
                    .Then(ctx => { 
                        ctx.Saga.PaymentDone = true; 
                        ctx.Saga.UpdatedAt = DateTime.UtcNow; 
                    })
                    .Activity(x => x.OfType<PublishSendEmailActivity>())
                    //.Unschedule(StepTimeout)
                    //.Schedule(StepTimeout, ctx => new Expired(ctx.Saga.CorrelationId))
                    .TransitionTo(Emailed),

                When(PayFail)
                    .ThenAsync(async ctx =>
                    {
                        if (ctx.Saga.InventoryReserved)
                            await ctx.Publish<ReleaseInventory>(new { ctx.Saga.CorrelationId, ctx.Saga.OrderId });
                    })
                    .TransitionTo(Failed)
                /*
                When(StepTimeout.Received)
                    .ThenAsync(async ctx =>
                    {
                        if (ctx.Saga.InventoryReserved)
                            await ctx.Publish<ReleaseInventory>(new { ctx.Saga.CorrelationId, ctx.Saga.OrderId });
                    })
                    .TransitionTo(Failed)
                */
            );

            During(Emailed,
                When(MailOk)
                    .Then(ctx => ctx.Saga.UpdatedAt = DateTime.UtcNow)
                    .Finalize()
            );

            SetCompletedWhenFinalized();
        }
    }
}
