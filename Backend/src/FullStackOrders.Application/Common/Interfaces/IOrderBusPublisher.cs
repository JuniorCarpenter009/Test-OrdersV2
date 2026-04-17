using FullStackOrders.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Common.Interfaces
{
    public interface IOrderBusPublisher
    {
        Task PublishOrderSubmittedAsync(OrderSubmitted message, CancellationToken cancellationToken = default);
    }
}
