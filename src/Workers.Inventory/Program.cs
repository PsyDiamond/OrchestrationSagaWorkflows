using Contracts;
using MassTransit;

var builder = Host.CreateApplicationBuilder(args);
var kafkaHost = builder.Configuration.GetSection("Kafka")["Host"];
builder.Services.AddMassTransit(x =>
{
    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });

    x.AddConsumer<ReserveInventoryConsumer>();
    x.AddRider(r =>
    {
        r.AddConsumer<ReserveInventoryConsumer>();
        r.AddProducer<IInventoryReserved>("wf.inventory.reserved");
        r.AddProducer<IInventoryFailed>("wf.inventory.failed");

        r.UsingKafka((ctx, k) =>
        {
            k.Host(kafkaHost);
            k.TopicEndpoint<ReserveInventory>("wf.inventory.reserve", "inventory-worker", e =>
            {
                e.CreateIfMissing(o =>
                {
                    o.NumPartitions = 1;
                    o.ReplicationFactor = 1;
                });

                e.ConfigureConsumer<ReserveInventoryConsumer>(ctx);
            });
        });
    });
    
});

var host = builder.Build();
host.Run();
