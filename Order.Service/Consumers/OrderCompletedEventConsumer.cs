using MassTransit;
using Order.Service.Contexts;
using Order.Service.Enums;
using Shared.OrderEvents;

namespace Order.Service.Consumers;

public class OrderCompletedEventConsumer : IConsumer<OrderCompletedEvent>
{
    private readonly OrderServiceDbContext _context;

    public OrderCompletedEventConsumer(OrderServiceDbContext context)
    {
        _context = context;
    }

    public async Task Consume(ConsumeContext<OrderCompletedEvent> context)
    {
        Models.Order order = await _context.Orders.FindAsync(context.Message.OrderId);
        if (order == null)
            throw new NullReferenceException();
        order.OrderStatus = OrderStatus.Completed;
        await _context.SaveChangesAsync();
    }
}