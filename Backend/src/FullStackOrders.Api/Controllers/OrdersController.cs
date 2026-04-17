using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace FullStackOrders.Api.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderSubmissionService _orderSubmissionService;

        public OrdersController(IOrderSubmissionService orderSubmissionService)
        {
            _orderSubmissionService = orderSubmissionService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(OrderDto), StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateOrderRequest request, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var response = await _orderSubmissionService.SubmitAsync(request, cancellationToken);
                return Accepted(response);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyCollection<OrderDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var orders = await _orderSubmissionService.GetAllAsync(cancellationToken);
            return Ok(orders);
        }
    }
}
