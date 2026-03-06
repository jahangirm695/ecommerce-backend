using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<CartService> _logger;

    public CartService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ILogger<CartService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<CartDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cartItems = await _unitOfWork.CartItems.FindAsync(c => c.UserId == userId, cancellationToken);
        
        var cartDto = new CartDto
        {
            Items = _mapper.Map<List<CartItemDto>>(cartItems)
        };

        return cartDto;
    }

    public async Task<CartDto> AddToCartAsync(Guid userId, AddToCartRequest request, CancellationToken cancellationToken = default)
    {
        // Verify product exists and has sufficient stock
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null || !product.IsActive)
            throw new KeyNotFoundException("Product not found");

        if (product.StockQuantity < request.Quantity)
            throw new InvalidOperationException("Insufficient stock");

        // Check if item already in cart
        var existingCartItems = await _unitOfWork.CartItems.FindAsync(
            c => c.UserId == userId && c.ProductId == request.ProductId, 
            cancellationToken);
        
        var existingCartItem = existingCartItems.FirstOrDefault();

        if (existingCartItem != null)
        {
            // Update quantity
            existingCartItem.Quantity += request.Quantity;
            existingCartItem.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.CartItems.UpdateAsync(existingCartItem, cancellationToken);
        }
        else
        {
            // Add new cart item
            var cartItem = new CartItem
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                ProductId = request.ProductId,
                Quantity = request.Quantity,
                CreatedAt = DateTime.UtcNow
            };
            await _unitOfWork.CartItems.AddAsync(cartItem, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} added to cart for user {UserId}", request.ProductId, userId);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<CartDto> UpdateCartItemAsync(Guid userId, UpdateCartItemRequest request, CancellationToken cancellationToken = default)
    {
        var cartItems = await _unitOfWork.CartItems.FindAsync(
            c => c.UserId == userId && c.ProductId == request.ProductId,
            cancellationToken);
        
        var cartItem = cartItems.FirstOrDefault();
        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found");

        // Verify stock
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            throw new KeyNotFoundException("Product not found");

        if (product.StockQuantity < request.Quantity)
            throw new InvalidOperationException("Insufficient stock");

        cartItem.Quantity = request.Quantity;
        cartItem.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.CartItems.UpdateAsync(cartItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Cart item updated for user {UserId}", userId);

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task RemoveFromCartAsync(Guid userId, RemoveFromCartRequest request, CancellationToken cancellationToken = default)
    {
        var cartItems = await _unitOfWork.CartItems.FindAsync(
            c => c.UserId == userId && c.ProductId == request.ProductId,
            cancellationToken);
        
        var cartItem = cartItems.FirstOrDefault();
        if (cartItem == null)
            throw new KeyNotFoundException("Cart item not found");

        await _unitOfWork.CartItems.DeleteAsync(cartItem, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Product {ProductId} removed from cart for user {UserId}", request.ProductId, userId);
    }

    public async Task ClearCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cartItems = await _unitOfWork.CartItems.FindAsync(c => c.UserId == userId, cancellationToken);
        
        foreach (var item in cartItems)
        {
            await _unitOfWork.CartItems.DeleteAsync(item, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Cart cleared for user {UserId}", userId);
    }
}
