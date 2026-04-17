using FullStackOrders.Api.Controllers;
using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Models;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace FullStackOrders.Tests.Api;

public class OrdersControllerTests
{
    private readonly Mock<IOrderSubmissionService> _orderSubmissionServiceMock = new();

    [Fact]
    public async Task Create_Should_ReturnAccepted_When_RequestIsValid()
    {
        // Arrange
        var controller = new OrdersController(_orderSubmissionServiceMock.Object);

        var request = new CreateOrderRequest
        {
            OrderNumber = "ORD-1001",
            Total = 2500.00m
        };

        var response = new OrderDto(
            Guid.NewGuid(),
            Guid.NewGuid(),
            "ORD-1001",
            2500.00m,
            "Received",
            null,
            DateTime.UtcNow,
            DateTime.UtcNow);

        _orderSubmissionServiceMock
            .Setup(x => x.SubmitAsync(It.IsAny<CreateOrderRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var result = await controller.Create(request, CancellationToken.None);

        // Assert
        var acceptedResult = Assert.IsType<AcceptedResult>(result);
        var value = Assert.IsType<OrderDto>(acceptedResult.Value);

        Assert.Equal("ORD-1001", value.OrderNumber);
        Assert.Equal("Received", value.Status);
    }

    [Fact]
    public async Task Create_Should_ReturnConflict_When_ServiceThrowsInvalidOperationException()
    {
        // Arrange
        var controller = new OrdersController(_orderSubmissionServiceMock.Object);

        var request = new CreateOrderRequest
        {
            OrderNumber = "ORD-1001",
            Total = 2500.00m
        };

        _orderSubmissionServiceMock
            .Setup(x => x.SubmitAsync(It.IsAny<CreateOrderRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("An order with number 'ORD-1001' already exists."));

        // Act
        var result = await controller.Create(request, CancellationToken.None);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result);
        Assert.NotNull(conflictResult.Value);
    }

    [Fact]
    public async Task GetAll_Should_ReturnOk_With_Orders()
    {
        // Arrange
        var controller = new OrdersController(_orderSubmissionServiceMock.Object);

        var orders = new List<OrderDto>
        {
            new(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "ORD-1001",
                1200.00m,
                "Processed",
                null,
                DateTime.UtcNow,
                DateTime.UtcNow)
        };

        _orderSubmissionServiceMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(orders);

        // Act
        var result = await controller.GetAll(CancellationToken.None);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var value = Assert.IsAssignableFrom<IReadOnlyCollection<OrderDto>>(okResult.Value);

        Assert.Single(value);
        Assert.Equal("ORD-1001", value.First().OrderNumber);
        Assert.Equal("Processed", value.First().Status);
    }
}