using MassTransit;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Order.Service.Contexts;
using Order.Service.Enums;
using Order.Service.ViewModels;
using Shared;
using Shared.Messages;
using Shared.OrderEvents;

namespace Order.Service.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly OrderServiceDbContext _context;
        private readonly ISendEndpointProvider _sendEndpointProvider;

        public OrdersController(OrderServiceDbContext context, ISendEndpointProvider sendEndpointProvider)
        {
            _context = context;
            _sendEndpointProvider = sendEndpointProvider;
        }
        [HttpPost]
        public async Task CreateOrder(CreateOrderVM model)
        {
            Models.Order order = new Models.Order()
            {
                BuyerId = model.BuyerId,
                OrderItems = model.OrderItems.Select(x => new Models.OrderItem()
                {
                    Count = x.Count,
                    ProductId = x.ProductId,
                    Price = x.Price
                }).ToList(),
                CreatedDate = DateTime.UtcNow,
                OrderStatus = OrderStatus.Suspend,
                TotalPrice = model.OrderItems.Sum(oi => oi.Price * oi.Count)
            };
            
            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync();
            OrderStartedEvent orderStartedEvent = new OrderStartedEvent()
            {
                OrderItems = model.OrderItems.Select(x => new OrderItemMessage()
                {
                    ProductId = x.ProductId,
                    Count = x.Count,
                    Price = x.Price
                }).ToList(),
                BuyerId = model.BuyerId,
                TotalPrice = model.OrderItems.Sum(oi => oi.Price * oi.Count),
                OrderId = order.Id
            };
            ISendEndpoint sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.StateMachineQueue}"));
            await sendEndpoint.Send(orderStartedEvent);
            await Console.Out.WriteLineAsync($"Order {order.Id} created");
        }
    }
}
