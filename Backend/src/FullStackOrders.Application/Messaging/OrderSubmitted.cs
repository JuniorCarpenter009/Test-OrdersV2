using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Models
{
	public sealed record OrderSubmitted(
	Guid CorrelationId,
	Guid OrderId,
	string OrderNumber,
	decimal Total,
	DateTime SubmittedAtUtc);
}
