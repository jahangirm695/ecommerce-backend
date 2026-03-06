using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Application.Services;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ECommerce.UnitTests.Services;

public class ProductServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<IMapper> _mapperMock;
    private readonly Mock<ICacheService> _cacheServiceMock;
    private readonly Mock<ILogger<ProductService>> _loggerMock;
    private readonly ProductService _productService;

    public ProductServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _mapperMock = new Mock<IMapper>();
        _cacheServiceMock = new Mock<ICacheService>();
        _loggerMock = new Mock<ILogger<ProductService>>();
        
        _productService = new ProductService(
            _unitOfWorkMock.Object,
            _mapperMock.Object,
            _cacheServiceMock.Object,
            _loggerMock.Object
        );
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsProductDto()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            Name = "Test Product",
            Price = 99.99m,
            StockQuantity = 10,
            IsActive = true
        };
        var productDto = new ProductDto
        {
            Id = productId,
            Name = "Test Product",
            Price = 99.99m
        };

        _cacheServiceMock.Setup(x => x.GetAsync<ProductDto>(It.IsAny<string>(), default))
            .ReturnsAsync((ProductDto?)null);
        _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(productId, default))
            .ReturnsAsync(product);
        _mapperMock.Setup(x => x.Map<ProductDto>(product))
            .Returns(productDto);

        // Act
        var result = await _productService.GetByIdAsync(productId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(productId, result.Id);
        Assert.Equal("Test Product", result.Name);
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsCreatedProduct()
    {
        // Arrange
        var createRequest = new CreateProductRequest
        {
            Name = "New Product",
            Description = "Test Description",
            Price = 49.99m,
            StockQuantity = 100,
            Category = "Electronics"
        };

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = createRequest.Name,
            Price = createRequest.Price,
            StockQuantity = createRequest.StockQuantity
        };

        var productDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };

        _mapperMock.Setup(x => x.Map<Product>(createRequest))
            .Returns(product);
        _mapperMock.Setup(x => x.Map<ProductDto>(It.IsAny<Product>()))
            .Returns(productDto);
        _unitOfWorkMock.Setup(x => x.Products.AddAsync(It.IsAny<Product>(), default))
            .ReturnsAsync(product);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(default))
            .ReturnsAsync(1);

        // Act
        var result = await _productService.CreateAsync(createRequest);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Product", result.Name);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_SoftDeletesProduct()
    {
        // Arrange
        var productId = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            Name = "Test Product",
            IsActive = true
        };

        _unitOfWorkMock.Setup(x => x.Products.GetByIdAsync(productId, default))
            .ReturnsAsync(product);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(default))
            .ReturnsAsync(1);

        // Act
        await _productService.DeleteAsync(productId);

        // Assert
        Assert.False(product.IsActive);
        _unitOfWorkMock.Verify(x => x.Products.UpdateAsync(product, default), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(default), Times.Once);
    }
}
