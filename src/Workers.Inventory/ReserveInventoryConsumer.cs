using Contracts;
using MassTransit;

internal class ReserveInventoryConsumer(ILogger<ReserveInventoryConsumer> log, ITopicProducer<IInventoryReserved> reservedPublisher) : IConsumer<ReserveInventory>
{
    public async Task Consume(ConsumeContext<ReserveInventory> ctx)
    {
        // бизнес - логика резервирования...
        var ok = true; // симуляция

        if (ok)
            await reservedPublisher.Produce(new { ctx.Message.CorrelationId, ctx.Message.OrderId });
        else
            await ctx.Publish<IInventoryFailed>(new { ctx.Message.CorrelationId, ctx.Message.OrderId, Reason = "No stock" });
    }
}