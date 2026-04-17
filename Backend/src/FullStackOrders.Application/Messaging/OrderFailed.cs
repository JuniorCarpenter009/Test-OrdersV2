using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Messaging
{
    public sealed record OrderFailed(
     Guid CorrelationId,
     Guid OrderId,
     string OrderNumber,
     decimal Total,
     string ErrorMessage,
     DateTime FailedAtUtc);
}
