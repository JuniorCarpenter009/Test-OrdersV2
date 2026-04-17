using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Models;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Infrastructure.Messaging
{
    public sealed class OrderBusPublisher : IOrderBusPublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public OrderBusPublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public Task PublishOrderSubmittedAsync(OrderSubmitted message, CancellationToken cancellationToken = default)
        {
            return _publishEndpoint.Publish(message, cancellationToken);
        }
    }
}
