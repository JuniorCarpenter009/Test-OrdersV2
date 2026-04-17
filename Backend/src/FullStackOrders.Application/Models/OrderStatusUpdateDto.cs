using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Models
{
    public sealed record OrderStatusUpdateDto(
    Guid OrderId,
    Guid CorrelationId,
    string OrderNumber,
    decimal Total,
    string Status,
    string? ErrorMessage,
    DateTime UpdatedAtUtc);
}
