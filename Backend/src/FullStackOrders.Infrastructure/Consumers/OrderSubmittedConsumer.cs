using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Messaging;
using FullStackOrders.Application.Models;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Infrastructure.Consumers
{
    public sealed class OrderSubmittedConsumer : IConsumer<OrderSubmitted>
    {
        private static readonly string[] FailureMessages =
        {
        "Inventory unavailable.",
        "Payment validation failed.",
        "Unexpected processing error."
    };

        private readonly IOrderRepository _orderRepository;
        private readonly IOrderStateNotifier _orderStateNotifier;
        private readonly ILogger<OrderSubmittedConsumer> _logger;

        public OrderSubmittedConsumer(
            IOrderRepository orderRepository,
            IOrderStateNotifier orderStateNotifier,
            ILogger<OrderSubmittedConsumer> logger)
        {
            _orderRepository = orderRepository;
            _orderStateNotifier = orderStateNotifier;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<OrderSubmitted> context)
        {
            _logger.LogInformation("Processing order {OrderNumber}", context.Message.OrderNumber);

            await Task.Delay(Random.Shared.Next(1000, 3000), context.CancellationToken);

            var order = await _orderRepository.GetByIdAsync(context.Message.OrderId, context.CancellationToken);
            if (order is null)
            {
                _logger.LogWarning("Order {OrderId} not found.", context.Message.OrderId);
                return;
            }

            var shouldFail = Random.Shared.Next(1, 101) <= 20;

            if (shouldFail)
            {
                var errorMessage = FailureMessages[Random.Shared.Next(FailureMessages.Length)];

                order.MarkFailed(errorMessage);
                await _orderRepository.UpdateAsync(order, context.CancellationToken);

                await context.Publish(
                    new OrderFailed(
                        order.CorrelationId,
                        order.Id,
                        order.OrderNumber,
                        order.Total,
                        errorMessage,
                        DateTime.UtcNow),
                    context.CancellationToken);

                await _orderStateNotifier.NotifyOrderUpdatedAsync(
                    new OrderStatusUpdateDto(
                        order.Id,
                        order.CorrelationId,
                        order.OrderNumber,
                        order.Total,
                        order.Status.ToString(),
                        order.ErrorMessage,
                        order.UpdatedAtUtc),
                    context.CancellationToken);

                return;
            }

            order.MarkProcessed();
            await _orderRepository.UpdateAsync(order, context.CancellationToken);

            await context.Publish(
                new OrderProcessed(
                    order.CorrelationId,
                    order.Id,
                    order.OrderNumber,
                    order.Total,
                    DateTime.UtcNow),
                context.CancellationToken);

            await _orderStateNotifier.NotifyOrderUpdatedAsync(
                new OrderStatusUpdateDto(
                    order.Id,
                    order.CorrelationId,
                    order.OrderNumber,
                    order.Total,
                    order.Status.ToString(),
                    order.ErrorMessage,
                    order.UpdatedAtUtc),
                context.CancellationToken);
        }
    }
}
