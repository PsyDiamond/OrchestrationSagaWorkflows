using Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Orchestrator;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();
var kafkaHost = builder.Configuration.GetSection("Kafka")["Host"];
var pgConnectionString = builder.Configuration.GetConnectionString("Workflows");

// EF для саги
builder.Services.AddDbContext<SagaDbContext>(o =>
    o.UseNpgsql(pgConnectionString));
builder.Services.AddMassTransit(x =>
{
    x.AddDelayedMessageScheduler();
    x.UsingInMemory((context, cfg) =>
    {
        cfg.UseDelayedMessageScheduler();
        cfg.ConfigureEndpoints(context);
    });

    x.SetKebabCaseEndpointNameFormatter();

    // State machine


    // Quartz для Schedule()
    //x.AddQuartzConsumers();
    

    x.AddRider(r =>
    {
        r.AddSagaStateMachine<OrderStateMachine, OrderSagaState>()
            .EntityFrameworkRepository(r =>
            {
                r.ConcurrencyMode = ConcurrencyMode.Optimistic;
                r.AddDbContext<DbContext, SagaDbContext>((provider, cfg) =>
                {
                    cfg.UseNpgsql(pgConnectionString);
                });
            });
        r.AddProducer<ReserveInventory>("wf.inventory.reserve");
        r.AddProducer<AuthorizePayment>("wf.payment.auth");
        r.AddProducer<SendEmail>("wf.email.send");

        r.UsingKafka((context, k) =>
        {
            k.Host(kafkaHost);

            // Saga endpoint
            k.TopicEndpoint<IStartOrder>("wf.order.start", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });

            // События от воркеров
            k.TopicEndpoint<IInventoryReserved>("wf.inventory.reserved", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });
            k.TopicEndpoint<IInventoryFailed>("wf.inventory.failed", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });
            k.TopicEndpoint<IPaymentAuthorized>("wf.payment.ok", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });
            k.TopicEndpoint<IPaymentFailed>("wf.payment.fail", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });
            k.TopicEndpoint<IEmailSent>("wf.email.sent", "orchestrator", e =>
            {
                e.ConfigureSaga<OrderSagaState>(context);
                e.CreateIfMissing();
            });
        });
    });
    
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

app.MapGet("/health", () => Results.Ok(new { status = "orchestrator-ok" }));

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SagaDbContext>();
    db.Database.Migrate();
}

app.Run();
