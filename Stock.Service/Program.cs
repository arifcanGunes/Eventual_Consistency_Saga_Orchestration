using MassTransit;
using MongoDB.Driver;
using Shared;
using Stock.Service.Consumers;
using Stock.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<StockRollbackMessageConsumer>();
    configurator.AddConsumer<OrderCreatedEventConsumer>();
    configurator.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(builder.Configuration.GetConnectionString("RabbitMQ"));
        cfg.ReceiveEndpoint(RabbitMQSettings.Stock_OrderCreatedEventQueue, e => e.ConfigureConsumer<OrderCreatedEventConsumer>(context));
        cfg.ReceiveEndpoint(RabbitMQSettings.Stock_RollbackMessageQueue, e => e.ConfigureConsumer<StockRollbackMessageConsumer>(context));
        
    });
});
builder.Services.AddSingleton<MongoDBService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

using IServiceScope scope = app.Services.CreateScope();
MongoDBService service = scope.ServiceProvider.GetService<MongoDBService>();
IMongoCollection<Stock.Service.Models.Stock> collection = service.GetCollection<Stock.Service.Models.Stock>();
if (!collection.FindSync(session => true).Any())
{
    await collection.InsertOneAsync(new Stock.Service.Models.Stock(){ ProductId = 1, Count = 240 });
    await collection.InsertOneAsync(new Stock.Service.Models.Stock(){ ProductId = 2, Count = 340 });
    await collection.InsertOneAsync(new Stock.Service.Models.Stock(){ ProductId = 3, Count = 440 });
    await collection.InsertOneAsync(new Stock.Service.Models.Stock(){ ProductId = 4, Count = 540 });
    await collection.InsertOneAsync(new Stock.Service.Models.Stock(){ ProductId = 5, Count = 640 });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();