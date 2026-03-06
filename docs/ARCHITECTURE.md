# E-Commerce Backend - Architecture Documentation

## Clean Architecture Overview

This project implements **Clean Architecture** (also known as Onion Architecture or Hexagonal Architecture), which provides:

- **Independence from frameworks**: Business logic doesn't depend on external frameworks
- **Testability**: Business rules can be tested without UI, database, or external services
- **Independence from UI**: UI can change without affecting business logic
- **Independence from database**: Can swap databases without changing business rules
- **Independence from external agencies**: Business rules don't know about the outside world

## Layer Dependencies

```
API → Application → Domain
         ↓
   Infrastructure → Domain
```

**Dependency Rule**: Dependencies only point inward. Inner layers know nothing about outer layers.

## Detailed Layer Breakdown

### 1. Domain Layer (Core)

**Purpose**: Contains all business entities and business logic

**Contents**:
- **Entities**: `User`, `Product`, `Order`, `OrderItem`, `CartItem`
- **Enums**: `OrderStatus`
- **Interfaces**: `IRepository<T>`, `IUnitOfWork`

**Characteristics**:
- No dependencies on other layers
- Pure C# classes
- Contains domain rules and validations
- Represents the heart of the business

**Example Entity**:
```csharp
public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    // Domain logic
}
```

### 2. Application Layer (Business Logic)

**Purpose**: Orchestrates business operations and use cases

**Contents**:
- **DTOs**: Data Transfer Objects for API contracts
- **Services**: Business logic implementation
- **Interfaces**: Service contracts
- **Mappings**: AutoMapper profiles
- **Validators**: Input validation (future enhancement)

**Key Services**:
- `AuthService`: Authentication and user registration
- `ProductService`: Product management with caching
- `CartService`: Shopping cart operations
- `OrderService`: Order processing with transactions
- `PaymentService`: Payment processing simulation

**Characteristics**:
- Depends only on Domain layer
- Contains use cases and workflows
- Implements business rules
- Defines interfaces for infrastructure

**Example Service Method**:
```csharp
public async Task<OrderDto> CreateOrderAsync(Guid userId, CreateOrderRequest request)
{
    // 1. Validate cart
    // 2. Begin transaction
    // 3. Reserve inventory
    // 4. Create order
    // 5. Commit transaction
    // 6. Clear cart
}
```

### 3. Infrastructure Layer (Data & External Services)

**Purpose**: Implements data access and external service integration

**Contents**:
- **Data**: `ApplicationDbContext`, EF Core configurations
- **Repositories**: Generic repository implementation
- **UnitOfWork**: Transaction management
- **Cache**: Redis caching service
- **Migrations**: Database schema changes

**Key Components**:
- **DbContext**: Entity Framework Core database context
- **Repository Pattern**: Generic data access
- **Unit of Work**: Coordinates multiple repositories
- **RedisCacheService**: Distributed caching

**Characteristics**:
- Implements interfaces from Domain and Application
- Contains EF Core, Redis, and other infrastructure code
- Can be swapped without affecting business logic

**Database Indexes**:
```csharp
// Optimized for query performance
entity.HasIndex(e => e.Email).IsUnique();
entity.HasIndex(e => e.Category);
entity.HasIndex(e => e.Price);
entity.HasIndex(e => e.CreatedAt);
```

### 4. API Layer (Presentation)

**Purpose**: Exposes HTTP endpoints and handles HTTP concerns

**Contents**:
- **Controllers**: REST API endpoints
- **Middleware**: Request/response processing
- **Filters**: Cross-cutting concerns
- **Configuration**: Startup, dependency injection

**Key Controllers**:
- `AuthController`: `/api/auth/*`
- `ProductsController`: `/api/products/*`
- `CartController`: `/api/cart/*`
- `OrdersController`: `/api/orders/*`
- `PaymentsController`: `/api/payments/*`

**HTTP Features**:
- JWT Authentication
- Role-based Authorization
- Rate Limiting
- Response Caching
- CORS Configuration
- Swagger Documentation

## Design Patterns Used

### 1. Repository Pattern
Abstracts data access logic

```csharp
public interface IRepository<T>
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}
```

### 2. Unit of Work Pattern
Manages transactions across multiple repositories

```csharp
public interface IUnitOfWork
{
    IRepository<User> Users { get; }
    IRepository<Product> Products { get; }
    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
}
```

### 3. Dependency Injection
All services are registered in DI container

```csharp
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```

### 4. DTO Pattern
Separates internal entities from API contracts

```csharp
// Entity (Domain)
public class Product { ... }

// DTO (Application)
public class ProductDto { ... }
public class CreateProductRequest { ... }
```

### 5. CQRS Principles
Separate read and write operations

- **Commands**: Create, Update, Delete (modify state)
- **Queries**: Get, GetAll, Search (read state)

## Data Flow

### Example: Creating an Order

```
1. User Request (API Layer)
   ↓
2. OrdersController.CreateOrder()
   ↓
3. OrderService.CreateOrderAsync() (Application Layer)
   ↓
4. Validation & Business Logic
   ↓
5. UnitOfWork.BeginTransaction() (Infrastructure)
   ↓
6. Reserve Inventory (Domain Rules)
   ↓
7. Create Order Entity (Domain)
   ↓
8. Save to Database (Infrastructure)
   ↓
9. UnitOfWork.CommitTransaction()
   ↓
10. Return OrderDto (Application)
    ↓
11. HTTP 201 Response (API Layer)
```

## Caching Strategy

### Product Caching
- **Cache Key Pattern**: `product:{id}` or `products:{filters}`
- **TTL**: 5-10 minutes
- **Invalidation**: On product update/delete

```csharp
// Read-through cache
var cached = await _cache.GetAsync<ProductDto>(key);
if (cached != null) return cached;

var product = await _repository.GetByIdAsync(id);
await _cache.SetAsync(key, product, TimeSpan.FromMinutes(10));
return product;
```

## Transaction Management

### Order Creation Flow
```csharp
await _unitOfWork.BeginTransactionAsync();
try
{
    // 1. Validate cart items
    // 2. Reserve inventory
    // 3. Create order
    // 4. Create order items
    await _unitOfWork.CommitTransactionAsync();
}
catch
{
    await _unitOfWork.RollbackTransactionAsync();
    throw;
}
```

## Security Architecture

### Authentication Flow
1. User registers → Password hashed with BCrypt
2. User logs in → JWT token generated
3. User makes request → Token validated
4. Claims extracted → Authorization checked

### Authorization Levels
- **Anonymous**: Register, Login, View Products
- **Customer**: Cart operations, Create orders
- **Admin**: Manage products, Update order status

## Performance Optimizations

### Database Level
- Indexed columns for fast queries
- Pagination to limit result sets
- Async operations for I/O

### Application Level
- Redis caching for hot data
- Response caching for GET endpoints
- Connection pooling

### API Level
- Rate limiting (60 req/min, 1000 req/hour)
- Compression (future enhancement)
- CDN for static assets (future enhancement)

## Scalability Considerations

### Horizontal Scaling
- Stateless API (JWT tokens)
- Redis for distributed caching
- Database read replicas (future)

### Vertical Scaling
- Async/await throughout
- Efficient queries with indexes
- Connection pooling

### High Availability
- Docker containerization
- Health checks configured
- Load balancer ready

## Testing Strategy

### Unit Tests
- Service layer business logic
- Repository implementations
- Isolated with mocks

### Integration Tests (Future)
- API endpoints
- Database operations
- Cache operations

### Performance Tests (Future)
- Load testing
- Stress testing
- Endurance testing

## Monitoring & Logging

### Structured Logging with Serilog
```csharp
_logger.LogInformation("Order {OrderId} created for user {UserId}", 
    orderId, userId);
```

### Log Levels
- **Information**: Successful operations
- **Warning**: Validation failures, not found
- **Error**: Exceptions, system errors

### Future Enhancements
- Application Performance Monitoring (APM)
- Distributed tracing
- Metrics collection

## Deployment Architecture

```
┌─────────────┐
│ Load        │
│ Balancer    │
└──────┬──────┘
       │
   ┌───▼───┬───────┬───────┐
   │ API 1 │ API 2 │ API 3 │ (Horizontal Scale)
   └───┬───┴───┬───┴───┬───┘
       │       │       │
   ┌───▼───────▼───────▼───┐
   │      PostgreSQL        │
   │   (with replication)   │
   └────────────────────────┘
           ▲
           │
   ┌───────▼────────┐
   │     Redis      │
   │    Cluster     │
   └────────────────┘
```

## Future Enhancements

1. **Event-Driven Architecture**
   - Message queue (RabbitMQ/Kafka)
   - Event sourcing for orders

2. **Microservices Split**
   - Product Service
   - Order Service
   - Payment Service
   - User Service

3. **Advanced Features**
   - Real-time notifications (SignalR)
   - Image upload (Azure Blob/S3)
   - Email notifications
   - SMS notifications

4. **DevOps**
   - CI/CD pipeline
   - Kubernetes deployment
   - Automated testing
   - Blue-green deployment

## Conclusion

This architecture provides:
- ✅ Maintainability through separation of concerns
- ✅ Testability with isolated business logic
- ✅ Scalability through stateless design
- ✅ Flexibility to swap technologies
- ✅ Production-ready patterns and practices
