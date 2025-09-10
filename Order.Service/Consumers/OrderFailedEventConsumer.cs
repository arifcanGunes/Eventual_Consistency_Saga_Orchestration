using MassTransit;
using Order.Service.Contexts;
using Order.Service.Enums;
using Shared.OrderEvents;

namespace Order.Service.Consumers;

public class OrderFailedEventConsumer : IConsumer<OrderFailedEvent>
{
    private readonly OrderServiceDbContext _context;

    public OrderFailedEventConsumer(OrderServiceDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<OrderFailedEvent> context)
    {
        Models.Order order = await _context.Orders.FindAsync(context.Message.OrderId);
        if (order == null)
            throw new NullReferenceException();
        order.OrderStatus = OrderStatus.Failed;
        await _context.SaveChangesAsync();
    }
}