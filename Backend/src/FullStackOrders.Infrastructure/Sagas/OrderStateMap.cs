using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MassTransit;

namespace FullStackOrders.Infrastructure.Sagas
{
    public class OrderStateMap : SagaClassMap<OrderState>
    {
        protected override void Configure(EntityTypeBuilder<OrderState> entity, ModelBuilder model)
        {
            entity.ToTable("OrderStates");

            entity.Property(x => x.CurrentState)
                .HasMaxLength(64);

            entity.Property(x => x.OrderNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.Total)
                .HasPrecision(18, 2);

            entity.Property(x => x.ErrorMessage)
                .HasMaxLength(500);

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            entity.Property(x => x.UpdatedAtUtc)
                .IsRequired();
        }
    }
}
