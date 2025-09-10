using MassTransit;
using MongoDB.Driver;
using Shared.Messages;
using Stock.Service.Services;

namespace Stock.Service.Consumers;

public class StockRollbackMessageConsumer : IConsumer<StockRollbackMessage>
{
    private MongoDBService _service;

    public StockRollbackMessageConsumer(MongoDBService service)
    {
        _service = service;
    }

    public async Task Consume(ConsumeContext<StockRollbackMessage> context)
    {
        IMongoCollection<Models.Stock> stockCollection = _service.GetCollection<Models.Stock>();
        foreach (var orderItem in context.Message.OrderItems)
        {
            Models.Stock stock =await (await stockCollection.FindAsync(s => s.ProductId == orderItem.ProductId)).FirstOrDefaultAsync();
            stock.Count += orderItem.Count;
            await stockCollection.FindOneAndReplaceAsync(s=> s.ProductId == orderItem.ProductId, stock);
        }
    }
}