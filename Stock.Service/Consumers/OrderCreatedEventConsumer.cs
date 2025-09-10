using MassTransit;
using MongoDB.Driver;
using Shared;
using Shared.OrderEvents;
using Shared.StockEvents;
using Stock.Service.Services;

namespace Stock.Service.Consumers;

public class OrderCreatedEventConsumer : IConsumer<OrderCreatedEvent>
{
    private MongoDBService _service;
    private ISendEndpointProvider _sendEndpointProvider;

    public OrderCreatedEventConsumer(MongoDBService service, ISendEndpointProvider sendEndpointProvider)
    {
        _service = service;
        _sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Consume(ConsumeContext<OrderCreatedEvent> context)
    {
        List<bool> stockResults = new();
        var stockCollection = _service.GetCollection<Models.Stock>();
        foreach (var orderItem in context.Message.OrderItems)
        {
            stockResults.Add(await (await stockCollection.FindAsync(s => s.ProductId == orderItem.ProductId && s.Count >= orderItem.Count)).AnyAsync());
        }

        ISendEndpoint sendEndpoint =
            await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.StateMachineQueue}"));
        if (stockResults.TrueForAll(result => result.Equals(true)))
        {
            foreach (var orderItem in context.Message.OrderItems)
            {
                Models.Stock stock = await (await stockCollection.FindAsync(s => s.ProductId == orderItem.ProductId))
                    .FirstOrDefaultAsync();
                stock.Count -= orderItem.Count;
                await stockCollection.FindOneAndReplaceAsync(s => s.ProductId == orderItem.ProductId, stock);
            }

            StockReservedEvent stockReservedEvent = new StockReservedEvent(context.Message.CorrelationId)
            {
                OrderItems = context.Message.OrderItems
            };
            await sendEndpoint.Send(stockReservedEvent);
        }
        else
        {
            StockNotReservedEvent stockNotReservedEvent = new StockNotReservedEvent(context.Message.CorrelationId)
            {
                Message = "Stokta sıkıntı var..."
            };
            await sendEndpoint.Send(stockNotReservedEvent);
        }
        
        
    }
}