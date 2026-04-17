using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Messaging;
using FullStackOrders.Application.Models;
using FullStackOrders.Application.Orders.Services;
using FullStackOrders.Domain.Entities;
using Moq;
using Xunit;

namespace FullStackOrders.Tests.Application;

public class OrderSubmissionServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock = new();
    private readonly Mock<IOrderBusPublisher> _orderBusPublisherMock = new();
    private readonly Mock<IOrderStateNotifier> _orderStateNotifierMock = new();

    private readonly OrderSubmissionService _sut;

    public OrderSubmissionServiceTests()
    {
        _sut = new OrderSubmissionService(
            _orderRepositoryMock.Object,
            _orderBusPublisherMock.Object,
            _orderStateNotifierMock.Object);
    }

    [Fact]
    public async Task SubmitAsync_Should_CreateOrder_PublishAndNotify_When_RequestIsValid()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            OrderNumber = "ORD-1001",
            Total = 1500.75m
        };

        Order? savedOrder = null;
        OrderSubmitted? publishedMessage = null;
        OrderStatusUpdateDto? notifiedUpdate = null;

        _orderRepositoryMock
            .Setup(x => x.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        _orderRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((order, _) => savedOrder = order)
            .Returns(Task.CompletedTask);

        _orderBusPublisherMock
            .Setup(x => x.PublishOrderSubmittedAsync(It.IsAny<OrderSubmitted>(), It.IsAny<CancellationToken>()))
            .Callback<OrderSubmitted, CancellationToken>((message, _) => publishedMessage = message)
            .Returns(Task.CompletedTask);

        _orderStateNotifierMock
            .Setup(x => x.NotifyOrderUpdatedAsync(It.IsAny<OrderStatusUpdateDto>(), It.IsAny<CancellationToken>()))
            .Callback<OrderStatusUpdateDto, CancellationToken>((update, _) => notifiedUpdate = update)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.SubmitAsync(request, CancellationToken.None);

        // Assert
        Assert.NotNull(savedOrder);
        Assert.Equal("ORD-1001", savedOrder!.OrderNumber);
        Assert.Equal(1500.75m, savedOrder.Total);
        Assert.Equal("Received", result.Status);

        Assert.NotNull(publishedMessage);
        Assert.Equal(savedOrder.Id, publishedMessage!.OrderId);
        Assert.Equal(savedOrder.CorrelationId, publishedMessage.CorrelationId);
        Assert.Equal(savedOrder.OrderNumber, publishedMessage.OrderNumber);
        Assert.Equal(savedOrder.Total, publishedMessage.Total);

        Assert.NotNull(notifiedUpdate);
        Assert.Equal(savedOrder.Id, notifiedUpdate!.OrderId);
        Assert.Equal(savedOrder.CorrelationId, notifiedUpdate.CorrelationId);
        Assert.Equal("Received", notifiedUpdate.Status);

        _orderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Once);
        _orderBusPublisherMock.Verify(x => x.PublishOrderSubmittedAsync(It.IsAny<OrderSubmitted>(), It.IsAny<CancellationToken>()), Times.Once);
        _orderStateNotifierMock.Verify(x => x.NotifyOrderUpdatedAsync(It.IsAny<OrderStatusUpdateDto>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAsync_Should_ThrowInvalidOperationException_When_OrderAlreadyExists()
    {
        // Arrange
        var request = new CreateOrderRequest
        {
            OrderNumber = "ORD-1001",
            Total = 1500.75m
        };

        _orderRepositoryMock
            .Setup(x => x.ExistsByOrderNumberAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _sut.SubmitAsync(request, CancellationToken.None));

        // Assert
        Assert.Contains("ORD-1001", exception.Message);

        _orderRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()), Times.Never);
        _orderBusPublisherMock.Verify(x => x.PublishOrderSubmittedAsync(It.IsAny<OrderSubmitted>(), It.IsAny<CancellationToken>()), Times.Never);
        _orderStateNotifierMock.Verify(x => x.NotifyOrderUpdatedAsync(It.IsAny<OrderStatusUpdateDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}