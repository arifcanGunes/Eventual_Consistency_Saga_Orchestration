using MassTransit;
using Shared;
using Shared.PaymentEvents;

namespace Payment.Service.Consumers;

public class PaymentStartedEventConsumer : IConsumer<PaymentStartedEvent>
{
    private ISendEndpointProvider _sendEndpointProvider;

    public PaymentStartedEventConsumer(ISendEndpointProvider sendEndpointProvider)
    {
        _sendEndpointProvider = sendEndpointProvider;
    }

    public async Task Consume(ConsumeContext<PaymentStartedEvent> context)
    {
        ISendEndpoint sendEndpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{RabbitMQSettings.StateMachineQueue}"));
        if (true)
        {
            PaymentCompletedEvent paymentCompletedEvent = new PaymentCompletedEvent(context.Message.CorrelationId)
            {
            };
            await sendEndpoint.Send(paymentCompletedEvent);
        }
        else
        {
            PaymentFailedEvent paymentFailedEvent = new PaymentFailedEvent(context.Message.CorrelationId)
            {
                Message = "Bakiye Yetersiz...",
                OrderItems = context.Message.OrderItems
            };
            await sendEndpoint.Send(paymentFailedEvent);
        }
    }
}