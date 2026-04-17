using FullStackOrders.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Domain.Entities
{
    public class Order
    {
        private Order()
        {
        }

        private Order(Guid id, Guid correlationId, string orderNumber, decimal total)
        {
            Id = id;
            CorrelationId = correlationId;
            OrderNumber = orderNumber;
            Total = total;
            Status = OrderStatus.Received;
            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public Guid Id { get; private set; }

        public Guid CorrelationId { get; private set; }

        public string OrderNumber { get; private set; } = string.Empty;

        public decimal Total { get; private set; }

        public OrderStatus Status { get; private set; }

        public string? ErrorMessage { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime UpdatedAtUtc { get; private set; }

        public static Order Create(string orderNumber, decimal total)
        {
            if (string.IsNullOrWhiteSpace(orderNumber))
                throw new ArgumentException("OrderNumber is required.", nameof(orderNumber));

            if (total <= 0)
                throw new ArgumentException("Total must be greater than zero.", nameof(total));

            return new Order(
                Guid.NewGuid(),
                Guid.NewGuid(),
                orderNumber.Trim(),
                total);
        }

        public void MarkProcessed()
        {
            Status = OrderStatus.Processed;
            ErrorMessage = null;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void MarkFailed(string errorMessage)
        {
            Status = OrderStatus.Failed;
            ErrorMessage = string.IsNullOrWhiteSpace(errorMessage)
                ? "Unexpected processing error."
                : errorMessage.Trim();

            UpdatedAtUtc = DateTime.UtcNow;
        }
    }

}
