using Contracts;
using MassTransit;
using Workers.Email;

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
        r.AddConsumer<EmailConsumer>();
        r.AddProducer<IEmailSent>("wf.email.sent");

        r.UsingKafka((ctx, k) =>
        {
            k.Host(kafkaHost);
            k.TopicEndpoint<SendEmail>("wf.email.send", "email-worker", e =>
            {
                e.CreateIfMissing(o =>
                {
                    o.NumPartitions = 1;
                    o.ReplicationFactor = 1;
                });

                e.ConfigureConsumer<EmailConsumer>(ctx);
            });
        });
    });

});

var host = builder.Build();
host.Run();
