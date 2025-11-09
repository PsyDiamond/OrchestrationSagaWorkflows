using Contracts;
using MassTransit;
using Workers.Payment;

var builder = Host.CreateApplicationBuilder(args);
var kafkaHost = builder.Configuration.GetSection("Kafka")["Host"];

builder.Services.AddMassTransit(x =>
{
    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });

    x.AddRider(r =>
    {
        r.AddConsumer<PaymentConsumer>();
        r.AddProducer<IPaymentAuthorized>("wf.payment.ok");
        r.AddProducer<IPaymentFailed>("wf.payment.fail");

        r.UsingKafka((ctx, k) =>
        {
            k.Host(kafkaHost);
            k.TopicEndpoint<AuthorizePayment>("wf.payment.auth", "payment-worker", e =>
            {
                e.CreateIfMissing(o =>
                {
                    o.NumPartitions = 1;
                    o.ReplicationFactor = 1;
                });

                e.ConfigureConsumer<PaymentConsumer>(ctx);
            });
        });
    });

});

var host = builder.Build();
host.Run();
