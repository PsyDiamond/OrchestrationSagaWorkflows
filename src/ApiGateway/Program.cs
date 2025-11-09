using ApiGateway;
using Contracts;
using MassTransit;
using MassTransit.KafkaIntegration;
using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using Serilog;

var builder = WebApplication.CreateBuilder(args);
var kafkaHost = builder.Configuration.GetValue<string>("Kafka:Host");
var pgConnectionString = builder.Configuration.GetConnectionString("Workflows");

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Services.AddDbContext<OrderStatusDbContext>(options =>
{
    options.UseNpgsql(pgConnectionString);
});

builder.Services.AddMassTransit(x =>
{
    x.UsingInMemory((context, cfg) =>
    {
        cfg.ConfigureEndpoints(context);
    });

    x.AddRider(r =>
    {
        r.AddProducer<IStartOrder>("wf.order.start");
        r.UsingKafka((context, cfg) =>
        {
            cfg.Host(kafkaHost);

        });
    });
});

builder.Services.AddOptions<MassTransitHostOptions>()
    .Configure(options =>
    {
        options.WaitUntilStarted = true;
    });

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
/// <summary>
/// Запуск нового бизнес-процесса (Saga Workflow) по заказу.
/// </summary>
app.MapPost("/api/orders", async (
    StartOrderRequest request,
    ITopicProducer<IStartOrder> publishEndpoint,
    ILoggerFactory loggerFactory) =>
{
    var logger = loggerFactory.CreateLogger("StartOrder");

    if (string.IsNullOrWhiteSpace(request.OrderId))
        return Results.BadRequest(new { error = "OrderId is required" });

    if (request.Amount <= 0)
        return Results.BadRequest(new { error = "Amount must be greater than zero" });

    var correlationId = Guid.NewGuid();

    logger.LogInformation(
        "Starting order workflow. CorrelationId={CorrelationId}, OrderId={OrderId}, Amount={Amount} {Currency}",
        correlationId, request.OrderId, request.Amount, request.Currency);

    await publishEndpoint.Produce(new
    {
        CorrelationId = correlationId,
        request.OrderId,
        request.Amount,
        request.Currency
    });

    // 202 Accepted + Location для запроса статуса
    var statusUrl = $"/api/orders/{correlationId}";
    return Results.Accepted(statusUrl, new
    {
        correlationId,
        statusUrl
    });
})
.WithName("StartOrder")
.Produces(StatusCodes.Status202Accepted)
.Produces(StatusCodes.Status400BadRequest);

/// <summary>
/// Получить статус процесса по CorrelationId.
/// </summary>
app.MapGet("/api/orders/{correlationId:guid}", async (
    Guid correlationId,
    OrderStatusDbContext db,
    ILoggerFactory loggerFactory) =>
{
    var logger = loggerFactory.CreateLogger("GetOrderStatus");

    var entity = await db.Orders
        .AsNoTracking()
        .FirstOrDefaultAsync(x => x.CorrelationId == correlationId);

    if (entity is null)
    {
        logger.LogInformation("Order workflow not found. CorrelationId={CorrelationId}", correlationId);
        return Results.NotFound(new { error = "Workflow not found" });
    }

    var response = new OrderStatusResponse
    {
        CorrelationId = entity.CorrelationId,
        OrderId = entity.OrderId,
        State = entity.CurrentState,
        CreatedAt = entity.CreatedAt,
        UpdatedAt = entity.UpdatedAt
    };

    return Results.Ok(response);
})
.WithName("GetOrderStatus")
.Produces<OrderStatusResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

/// <summary>
/// Поиск по OrderId (удобно для демо и просмотра в UI).
/// </summary>
app.MapGet("/api/orders", async (
    string? orderId,
    OrderStatusDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(orderId))
    {
        // можно вернуть последние N
        var last = await db.Orders
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(20)
            .Select(x => new OrderStatusResponse
            {
                CorrelationId = x.CorrelationId,
                OrderId = x.OrderId,
                State = x.CurrentState,
                CreatedAt = x.CreatedAt,
                UpdatedAt = x.UpdatedAt
            })
            .ToListAsync();

        return Results.Ok(last);
    }

    var items = await db.Orders
        .AsNoTracking()
        .Where(x => x.OrderId == orderId)
        .OrderByDescending(x => x.CreatedAt)
        .Select(x => new OrderStatusResponse
        {
            CorrelationId = x.CorrelationId,
            OrderId = x.OrderId,
            State = x.CurrentState,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt
        })
        .ToListAsync();

    return Results.Ok(items);
})
.WithName("SearchOrders")
.Produces<List<OrderStatusResponse>>(StatusCodes.Status200OK);

app.Run();
