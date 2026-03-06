using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ECommerce.UnitTests.Services;

public class OrderServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ICartService> _cartServiceMock;
    private readonly Mock<ILogger<OrderService>> _loggerMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _cartServiceMock = new Mock<ICartService>();
        _loggerMock = new Mock<ILogger<OrderService>>();
        
        _orderService = new OrderService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _cartServiceMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task CreateOrderAsync_WithValidCart_CreatesOrderAndReservesInventory()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var request = new CreateOrderRequest { ShippingAddress = "123 Test St" };

        var cartItems = new List<CartItem>
        {
            new CartItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProductId = productId,
                Quantity = 2
            }
        };

        var product = new Product
        {
            Id = productId,
            Name = "Test Product",
            Price = 50.00m,
            StockQuantity = 10
        };

        _unitOfWorkMock.Setup(x => x.CartItems.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<CartItem, bool>>>(), default))
            .ReturnsAsync(cartItems);
        _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(productId, default))
            .ReturnsAsync(product);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync(default))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync(default))
            .Returns(Task.CompletedTask);

        // Act
        await _orderService.CreateOrderAsync(userId, request);

        // Assert
        Assert.Equal(8, product.StockQuantity); // 10 - 2
        _unitOfWorkMock.Verify(x => x.Products.UpdateAsync(product, default), Times.Once);
        _unitOfWorkMock.Verify(x => x.Orders.AddAsync(It.IsAny<Order>(), default), Times.Once);
        _cartServiceMock.Verify(x => x.ClearCartAsync(userId, default), Times.Once);
    }

    [Fact]
    public async Task CreateOrderAsync_WithEmptyCart_ThrowsInvalidOperationException()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var request = new CreateOrderRequest { ShippingAddress = "123 Test St" };
        var emptyCart = new List<CartItem>();

        _unitOfWorkMock.Setup(x => x.CartItems.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<CartItem, bool>>>(), default))
            .ReturnsAsync(emptyCart);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _orderService.CreateOrderAsync(userId, request));
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ValidOrder_UpdatesStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            Status = OrderStatus.Pending
        };

        _unitOfWorkMock.Setup(x => x.Orders.GetByIdAsync(orderId, default))
            .ReturnsAsync(order);

        // Act
        await _orderService.UpdateOrderStatusAsync(orderId, OrderStatus.Paid);

        // Assert
        Assert.Equal(OrderStatus.Paid, order.Status);
        Assert.NotNull(order.PaidAt);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }
}
