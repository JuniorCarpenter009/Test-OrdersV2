using FullStackOrders.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Common.Interfaces
{
    public interface IOrderStateNotifier
    {
        Task NotifyOrderUpdatedAsync(OrderStatusUpdateDto update, CancellationToken cancellationToken = default);
    }
}
