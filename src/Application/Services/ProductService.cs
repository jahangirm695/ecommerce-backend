using AutoMapper;
using ECommerce.Application.DTOs;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICacheService _cacheService;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICacheService cacheService,
        ILogger<ProductService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task<ProductDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"product:{id}";
        var cachedProduct = await _cacheService.GetAsync<ProductDto>(cacheKey, cancellationToken);
        
        if (cachedProduct != null)
        {
            _logger.LogInformation("Product {ProductId} retrieved from cache", id);
            return cachedProduct;
        }

        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null || !product.IsActive)
            return null;

        var productDto = _mapper.Map<ProductDto>(product);
        await _cacheService.SetAsync(cacheKey, productDto, TimeSpan.FromMinutes(10), cancellationToken);
        
        return productDto;
    }

    public async Task<PagedResult<ProductDto>> GetAllAsync(ProductFilterRequest filter, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"products:{filter.Category}:{filter.MinPrice}:{filter.MaxPrice}:{filter.SearchTerm}:{filter.PageNumber}:{filter.PageSize}:{filter.SortBy}:{filter.SortDescending}";
        var cachedResult = await _cacheService.GetAsync<PagedResult<ProductDto>>(cacheKey, cancellationToken);
        
        if (cachedResult != null)
        {
            _logger.LogInformation("Products list retrieved from cache");
            return cachedResult;
        }

        var products = await _unitOfWork.Products.GetAllAsync(cancellationToken);
        var query = products.Where(p => p.IsActive).AsQueryable();

        // Apply filters
        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(p => p.Category.Equals(filter.Category, StringComparison.OrdinalIgnoreCase));

        if (filter.MinPrice.HasValue)
            query = query.Where(p => p.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);

        if (!string.IsNullOrEmpty(filter.SearchTerm))
            query = query.Where(p => p.Name.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase) ||
                                   p.Description.Contains(filter.SearchTerm, StringComparison.OrdinalIgnoreCase));

        // Apply sorting
        query = filter.SortBy.ToLower() switch
        {
            "name" => filter.SortDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => filter.SortDescending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            _ => filter.SortDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
        };

        var totalCount = query.Count();
        var items = query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToList();

        var result = new PagedResult<ProductDto>
        {
            Items = _mapper.Map<IEnumerable<ProductDto>>(items),
            TotalCount = totalCount,
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
        };

        await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(5), cancellationToken);
        
        return result;
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = _mapper.Map<Product>(request);
        product.Id = Guid.NewGuid();
        product.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveByPrefixAsync("products:", cancellationToken);

        _logger.LogInformation("Product {ProductId} created successfully", product.Id);
        
        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {id} not found");

        _mapper.Map(request, product);
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveAsync($"product:{id}", cancellationToken);
        await _cacheService.RemoveByPrefixAsync("products:", cancellationToken);

        _logger.LogInformation("Product {ProductId} updated successfully", id);
        
        return _mapper.Map<ProductDto>(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null)
            throw new KeyNotFoundException($"Product with ID {id} not found");

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Invalidate cache
        await _cacheService.RemoveAsync($"product:{id}", cancellationToken);
        await _cacheService.RemoveByPrefixAsync("products:", cancellationToken);

        _logger.LogInformation("Product {ProductId} deleted successfully", id);
    }
}
