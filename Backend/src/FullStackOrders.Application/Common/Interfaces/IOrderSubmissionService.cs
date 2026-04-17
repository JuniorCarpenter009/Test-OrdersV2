using FullStackOrders.Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.Common.Interfaces
{
    public interface IOrderSubmissionService
    {
        Task<OrderDto> SubmitAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

        Task<IReadOnlyCollection<OrderDto>> GetAllAsync(CancellationToken cancellationToken = default);
    }
}
