using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Models;
using FullStackOrders.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Orders.Services
{
    public sealed class OrderSubmissionService : IOrderSubmissionService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderBusPublisher _orderBusPublisher;
        private readonly IOrderStateNotifier _orderStateNotifier;

        public OrderSubmissionService(
            IOrderRepository orderRepository,
            IOrderBusPublisher orderBusPublisher,
            IOrderStateNotifier orderStateNotifier)
        {
            _orderRepository = orderRepository;
            _orderBusPublisher = orderBusPublisher;
            _orderStateNotifier = orderStateNotifier;
        }

        public async Task<OrderDto> SubmitAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
        {
            var orderNumber = request.OrderNumber.Trim();

            var exists = await _orderRepository.ExistsByOrderNumberAsync(orderNumber, cancellationToken);
            if (exists)
                throw new InvalidOperationException($"An order with number '{orderNumber}' already exists.");

            var order = Order.Create(orderNumber, request.Total);

            await _orderRepository.AddAsync(order, cancellationToken);

            await _orderBusPublisher.PublishOrderSubmittedAsync(
                new OrderSubmitted(
                    order.CorrelationId,
                    order.Id,
                    order.OrderNumber,
                    order.Total,
                    DateTime.UtcNow),
                cancellationToken);

            await _orderStateNotifier.NotifyOrderUpdatedAsync(
                new OrderStatusUpdateDto(
                    order.Id,
                    order.CorrelationId,
                    order.OrderNumber,
                    order.Total,
                    order.Status.ToString(),
                    order.ErrorMessage,
                    order.UpdatedAtUtc),
                cancellationToken);

            return Map(order);
        }

        public async Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var orders = await _orderRepository.ListAsync(cancellationToken);
            return orders.Select(Map).ToList();
        }

        private static OrderDto Map(Order order) =>
            new(
                order.Id,
                order.CorrelationId,
                order.OrderNumber,
                order.Total,
                order.Status.ToString(),
                order.ErrorMessage,
                order.CreatedAtUtc,
                order.UpdatedAtUtc);
    }
}
