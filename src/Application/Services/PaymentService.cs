using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderService _orderService;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(
        IUnitOfWork unitOfWork,
        IOrderService orderService,
        ILogger<PaymentService> logger)
    {
        _unitOfWork = unitOfWork;
        _orderService = orderService;
        _logger = logger;
    }

    public async Task<PaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request, CancellationToken cancellationToken = default)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null)
            throw new KeyNotFoundException($"Order {request.OrderId} not found");

        if (order.Status != OrderStatus.Pending)
            throw new InvalidOperationException("Order is not in pending status");

        // Simulate payment processing
        await Task.Delay(1000, cancellationToken); // Simulate API call delay

        // Mock payment logic - 95% success rate
        var random = new Random();
        var isSuccessful = random.Next(100) < 95;

        if (isSuccessful)
        {
            // Generate mock payment intent ID
            var paymentIntentId = $"pi_{Guid.NewGuid():N}";
            
            order.PaymentIntentId = paymentIntentId;
            order.Status = OrderStatus.Paid;
            order.PaidAt = DateTime.UtcNow;
            order.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Payment processed successfully for order {OrderId}", request.OrderId);

            return new PaymentResponse
            {
                Success = true,
                PaymentIntentId = paymentIntentId,
                Message = "Payment processed successfully"
            };
        }
        else
        {
            _logger.LogWarning("Payment failed for order {OrderId}", request.OrderId);

            return new PaymentResponse
            {
                Success = false,
                Message = "Payment processing failed. Please try again."
            };
        }
    }
}
