# Quick Start Guide

## Prerequisites Check

Before starting, ensure you have:

- [ ] Docker Desktop installed and running
- [ ] .NET 8 SDK installed (for local development)
- [ ] Git installed
- [ ] Postman or similar API client (optional)

## 🚀 Fastest Way to Get Started (Docker)

### Step 1: Clone and Start

```bash
git clone <your-repo-url>
cd ecommerce-backend
docker-compose up --build
```

Wait for all services to start (approximately 2-3 minutes).

### Step 2: Verify Services

Check if all services are running:

```bash
docker-compose ps
```

You should see:
- ✅ ecommerce-api (API service)
- ✅ ecommerce-postgres (Database)
- ✅ ecommerce-redis (Cache)

### Step 3: Access Swagger UI

Open your browser and go to:
```
http://localhost:5000/swagger
```

You should see the interactive API documentation.

## 📝 Your First API Calls

### 1. Register a User

**Request:**
```bash
curl -X POST http://localhost:5000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test123!",
    "firstName": "Test",
    "lastName": "User"
  }'
```

**Response:**
```json
{
  "token": "eyJhbGc...",
  "email": "test@example.com",
  "role": "Customer",
  "expiresAt": "2024-03-08T10:00:00Z"
}
```

**Save the token!** You'll need it for authenticated requests.

### 2. Create a Product (Admin Required)

First, you need an admin account. Manually update the user role in the database OR use the first registered user as admin (modify the code to set role as "Admin").

**Request:**
```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "name": "MacBook Pro",
    "description": "16-inch, M3 Max chip",
    "price": 2499.99,
    "stockQuantity": 10,
    "category": "Electronics"
  }'
```

### 3. Get All Products

**Request:**
```bash
curl http://localhost:5000/api/products
```

**Response:**
```json
{
  "items": [...],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1
}
```

### 4. Add Product to Cart

**Request:**
```bash
curl -X POST http://localhost:5000/api/cart/add \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "productId": "PRODUCT_ID_FROM_PREVIOUS_STEP",
    "quantity": 2
  }'
```

### 5. Create an Order

**Request:**
```bash
curl -X POST http://localhost:5000/api/orders \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "shippingAddress": "123 Main St, City, State 12345"
  }'
```

**Response:**
```json
{
  "id": "order-uuid",
  "userId": "user-uuid",
  "totalAmount": 4999.98,
  "status": "Pending",
  "items": [...]
}
```

### 6. Process Payment

**Request:**
```bash
curl -X POST http://localhost:5000/api/payments/process \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -d '{
    "orderId": "ORDER_ID_FROM_PREVIOUS_STEP",
    "paymentMethod": "CreditCard",
    "cardNumber": "4111111111111111"
  }'
```

**Response:**
```json
{
  "success": true,
  "paymentIntentId": "pi_xxxxx",
  "message": "Payment processed successfully"
}
```

## 📦 Using Postman Collection

### Import the Collection

1. Open Postman
2. Click **Import**
3. Select `docs/Postman_Collection.json`
4. The collection will be imported with all endpoints

### Set Environment Variables

1. Create a new environment in Postman
2. Add variable: `base_url` = `http://localhost:5000`
3. Add variable: `auth_token` = (will be auto-filled after login)
4. Add variable: `product_id` = (will be auto-filled after product creation)
5. Add variable: `order_id` = (will be auto-filled after order creation)

### Run Requests in Order

1. **Register User** (saves token automatically)
2. **Create Product** (saves product_id automatically)
3. **Add to Cart**
4. **Create Order** (saves order_id automatically)
5. **Process Payment**

## 🔧 Local Development (Without Docker)

### Prerequisites

1. Install PostgreSQL 16
2. Install Redis
3. Create database:
   ```sql
   CREATE DATABASE ecommerce;
   ```

### Update Configuration

Edit `src/API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ecommerce;Username=YOUR_USER;Password=YOUR_PASSWORD",
    "Redis": "localhost:6379"
  }
}
```

### Run the Application

```bash
cd src/API
dotnet restore
dotnet ef database update
dotnet run
```

The API will be available at:
- HTTPS: `https://localhost:7000`
- HTTP: `http://localhost:5000`

## 🧪 Running Tests

```bash
cd tests/UnitTests
dotnet test
```

Expected output:
```
Passed!  - Failed:     0, Passed:     X, Skipped:     0
```

## 🐛 Troubleshooting

### Docker Issues

**Problem:** "Port already in use"
```bash
# Find and stop conflicting services
docker-compose down
# Or change ports in docker-compose.yml
```

**Problem:** "Database connection failed"
```bash
# Wait for PostgreSQL to be ready
docker-compose logs postgres
# Look for: "database system is ready to accept connections"
```

**Problem:** "Redis connection timeout"
```bash
# Check Redis is running
docker-compose logs redis
# Restart if needed
docker-compose restart redis
```

### API Issues

**Problem:** "401 Unauthorized"
- Check if token is included in Authorization header
- Verify token hasn't expired (24 hour expiry)
- Re-login to get a new token

**Problem:** "403 Forbidden"
- Check user role (Customer vs Admin)
- Admin endpoints require "Admin" role
- Update user role in database if needed

**Problem:** "500 Internal Server Error"
```bash
# Check API logs
docker-compose logs api
# Look for detailed error messages
```

## 📊 Monitoring

### View Logs

```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f api
docker-compose logs -f postgres
docker-compose logs -f redis
```

### Database Access

```bash
# Connect to PostgreSQL
docker exec -it ecommerce-postgres psql -U postgres -d ecommerce

# List tables
\dt

# Query users
SELECT * FROM "Users";

# Exit
\q
```

### Redis Access

```bash
# Connect to Redis
docker exec -it ecommerce-redis redis-cli

# Check cached keys
KEYS *

# Get a cached value
GET product:xxx-xxx-xxx

# Exit
exit
```

## 🎯 Next Steps

1. **Explore the API**
   - Try all endpoints in Swagger
   - Test error scenarios
   - Check rate limiting

2. **Review the Code**
   - Study Clean Architecture layers
   - Understand the design patterns
   - Read the documentation

3. **Customize**
   - Add new features
   - Modify business logic
   - Extend the data model

4. **Deploy**
   - Push to GitHub
   - Deploy to Azure/AWS
   - Set up CI/CD

## 📚 Additional Resources

- [Full Documentation](README.md)
- [Architecture Guide](docs/ARCHITECTURE.md)
- [Postman Collection](docs/Postman_Collection.json)
- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Redis Documentation](https://redis.io/docs/)

## ✅ Success Checklist

After completing this guide, you should be able to:

- [x] Start the application with Docker
- [x] Access Swagger documentation
- [x] Register and authenticate users
- [x] Create and manage products
- [x] Add items to cart
- [x] Create and process orders
- [x] View logs and monitor services
- [x] Run unit tests

## 🆘 Getting Help

If you encounter issues:

1. Check the logs: `docker-compose logs`
2. Review the troubleshooting section above
3. Check the GitHub issues
4. Read the architecture documentation
5. Review the code comments

---

Happy coding! 🚀
