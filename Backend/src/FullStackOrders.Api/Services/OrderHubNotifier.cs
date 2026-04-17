using FullStackOrders.Api.Hubs;
using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Models;
using Microsoft.AspNetCore.SignalR;

namespace FullStackOrders.Api.Services
{
    public sealed class OrderHubNotifier : IOrderStateNotifier
    {
        private readonly IHubContext<OrdersHub> _hubContext;

        public OrderHubNotifier(IHubContext<OrdersHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task NotifyOrderUpdatedAsync(OrderStatusUpdateDto update, CancellationToken cancellationToken = default)
        {
            return _hubContext.Clients.All.SendAsync("orderUpdated", update, cancellationToken);
        }
    }
}
