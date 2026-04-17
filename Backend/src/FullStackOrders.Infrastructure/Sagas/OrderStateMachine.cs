using FullStackOrders.Application.Messaging;
using FullStackOrders.Application.Models;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Infrastructure.Sagas
{
    public class OrderStateMachine : MassTransitStateMachine<OrderState>
    {
        public State Received { get; private set; } = null!;
        public State Processed { get; private set; } = null!;
        public State Failed { get; private set; } = null!;

        public Event<OrderSubmitted> OrderSubmittedEvent { get; private set; } = null!;
        public Event<OrderProcessed> OrderProcessedEvent { get; private set; } = null!;
        public Event<OrderFailed> OrderFailedEvent { get; private set; } = null!;

        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            Event(() => OrderSubmittedEvent, cfg =>
            {
                cfg.CorrelateById(context => context.Message.CorrelationId);
                cfg.InsertOnInitial = true;

                cfg.SetSagaFactory(context => new OrderState
                {
                    CorrelationId = context.Message.CorrelationId,
                    OrderId = context.Message.OrderId,
                    OrderNumber = context.Message.OrderNumber,
                    Total = context.Message.Total,
                    CreatedAtUtc = DateTime.UtcNow,
                    UpdatedAtUtc = DateTime.UtcNow
                });
            });

            Event(() => OrderProcessedEvent, cfg =>
            {
                cfg.CorrelateById(context => context.Message.CorrelationId);
            });

            Event(() => OrderFailedEvent, cfg =>
            {
                cfg.CorrelateById(context => context.Message.CorrelationId);
            });

            Initially(
                When(OrderSubmittedEvent)
                    .Then(context =>
                    {
                        context.Saga.OrderId = context.Message.OrderId;
                        context.Saga.OrderNumber = context.Message.OrderNumber;
                        context.Saga.Total = context.Message.Total;
                        context.Saga.ErrorMessage = null;
                        context.Saga.UpdatedAtUtc = DateTime.UtcNow;
                    })
                    .TransitionTo(Received));

            During(Received,
                When(OrderProcessedEvent)
                    .Then(context =>
                    {
                        context.Saga.ErrorMessage = null;
                        context.Saga.UpdatedAtUtc = DateTime.UtcNow;
                    })
                    .TransitionTo(Processed)
                    .Finalize(),

                When(OrderFailedEvent)
                    .Then(context =>
                    {
                        context.Saga.ErrorMessage = context.Message.ErrorMessage;
                        context.Saga.UpdatedAtUtc = DateTime.UtcNow;
                    })
                    .TransitionTo(Failed)
                    .Finalize());

            SetCompletedWhenFinalized();
        }
    }
}
