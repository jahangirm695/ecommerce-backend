# E-Commerce Backend API

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![Microsoft SQL Server](https://img.shields.io/badge/Microsoft%20SQL%20Server-2022-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)
[![Redis](https://img.shields.io/badge/Redis-7.0-DC382D?logo=redis)](https://redis.io/)
[![Docker](https://img.shields.io/badge/Docker-Enabled-2496ED?logo=docker)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

A **production-grade, scalable, high-performance e-commerce backend API** built with **.NET 8**, implementing **Clean Architecture**, modern backend design patterns, and enterprise development practices.

---

# 🚀 Features

## Core Functionality

- JWT Authentication & Authorization with role-based access control
- Product Management with filtering, pagination, and sorting
- Shopping Cart with real-time inventory validation
- Order Processing with transactional integrity
- Payment Processing (mock payment gateway)
- Inventory Management with concurrency control

---

## Technical Features

- Clean Architecture (Domain, Application, Infrastructure, API)
- CQRS Pattern
- Repository & Unit of Work Patterns
- Redis Distributed Caching
- Rate Limiting
- Structured Logging using Serilog
- Swagger / OpenAPI Documentation
- Docker & Docker Compose
- Unit Testing with xUnit and Moq
- Database Migrations via Entity Framework Core
- Response Caching

---

# 📋 Table of Contents

- Architecture
- Tech Stack
- Project Structure
- Getting Started
- API Endpoints
- Database Schema
- Testing
- Deployment

---

# 🏗️ Architecture

This project follows **Clean Architecture** principles with strict separation of concerns.

```
API Layer (Presentation)
Controllers, Middleware

        ↓

Application Layer
Services, DTOs, Interfaces

        ↓

Domain Layer
Entities, Enums, Domain Logic

        ↑

Infrastructure Layer
EF Core, Database, Redis, External Services
```

---

## Layer Responsibilities

### Domain Layer

Contains core business entities and domain logic.

Includes:

- User
- Product
- Order
- OrderItem
- CartItem

The domain layer has **no dependencies** on external frameworks.

---

### Application Layer

Contains business rules and application logic.

Includes:

- DTOs
- Services
- Interfaces
- Validators
- Mappings

Depends only on the **Domain layer**.

---

### Infrastructure Layer

Handles external dependencies.

Includes:

- Entity Framework Core
- Redis caching
- Repository implementations
- Database configuration

Depends on **Domain + Application**.

---

### API Layer

Handles HTTP communication.

Includes:

- REST Controllers
- Authentication Middleware
- Swagger documentation
- Rate limiting

---

# 🛠️ Tech Stack

| Technology            | Purpose              | Version |
| --------------------- | -------------------- | ------- |
| .NET                  | Backend Framework    | 8.0     |
| C#                    | Programming Language | 12      |
| Microsoft SQL Server  | Primary Database     | 2022    |
| Redis                 | Distributed Cache    | 7       |
| Entity Framework Core | ORM                  | 8       |
| AutoMapper            | Object Mapping       | 12      |
| Serilog               | Logging              | 8       |
| Swagger / OpenAPI     | API Documentation    | 6       |
| xUnit                 | Unit Testing         | 2       |
| Moq                   | Mocking Framework    | 4       |
| Docker                | Containerization     | Latest  |

---

# 📁 Project Structure

```
ecommerce-backend
│
├── src
│   ├── API
│   │   ├── Controllers
│   │   │   ├── AuthController.cs
│   │   │   ├── ProductsController.cs
│   │   │   ├── CartController.cs
│   │   │   ├── OrdersController.cs
│   │   │   └── PaymentsController.cs
│   │   │
│   │   ├── Middleware
│   │   ├── Filters
│   │   └── Program.cs
│   │
│   ├── Application
│   │   ├── DTOs
│   │   ├── Interfaces
│   │   ├── Services
│   │   ├── Validators
│   │   └── Mappings
│   │
│   ├── Domain
│   │   ├── Entities
│   │   ├── Enums
│   │   └── Interfaces
│   │
│   └── Infrastructure
│       ├── Data
│       ├── Repositories
│       ├── Cache
│       └── Services
│
├── tests
│   └── UnitTests
│
├── docker-compose.yml
├── Dockerfile
├── ECommerce.sln
└── README.md
```

---

# 🚀 Getting Started

## Prerequisites

- .NET 8 SDK
- Docker Desktop
- Microsoft SQL Server
- Redis (optional if using Docker)

---

## Option 1: Run with Docker

Clone repository

```bash
git clone https://github.com/jahangirm695/ecommerce-backend.git
cd ecommerce-backend
```

Start services

```bash
docker-compose up --build
```

Access:

API  
http://localhost:5000

Swagger  
http://localhost:5000/swagger

---

## Option 2: Run Locally

Clone repo

```bash
git clone https://github.com/jahangirm695/ecommerce-backend.git
```

Restore dependencies

```bash
dotnet restore
```

Update connection string in:

```
src/API/appsettings.Development.json
```

Run migrations

```bash
dotnet ef database update
```

Run API

```bash
dotnet run
```

---

# 📡 API Endpoints

## Authentication

| Method | Endpoint           | Description   |
| ------ | ------------------ | ------------- |
| POST   | /api/auth/register | Register user |
| POST   | /api/auth/login    | Login user    |

---

## Products

| Method | Endpoint           | Description            |
| ------ | ------------------ | ---------------------- |
| GET    | /api/products      | List products          |
| GET    | /api/products/{id} | Get product            |
| POST   | /api/products      | Create product (Admin) |
| PUT    | /api/products/{id} | Update product (Admin) |
| DELETE | /api/products/{id} | Delete product (Admin) |

---

## Cart

| Method | Endpoint         |
| ------ | ---------------- |
| GET    | /api/cart        |
| POST   | /api/cart/add    |
| PUT    | /api/cart/update |
| POST   | /api/cart/remove |

---

## Orders

| Method | Endpoint                |
| ------ | ----------------------- |
| POST   | /api/orders             |
| GET    | /api/orders/{id}        |
| GET    | /api/orders/my          |
| PATCH  | /api/orders/{id}/status |

---

# 💾 Database Schema

Database: **Microsoft SQL Server 2022**

ORM: **Entity Framework Core**

---

## Users

```sql
Id UNIQUEIDENTIFIER PRIMARY KEY
Email NVARCHAR(255) UNIQUE
PasswordHash NVARCHAR(255)
FirstName NVARCHAR(100)
LastName NVARCHAR(100)
Role NVARCHAR(50)
CreatedAt DATETIME2
IsActive BIT
```

---

## Products

```sql
Id UNIQUEIDENTIFIER PRIMARY KEY
Name NVARCHAR(255)
Description NVARCHAR(MAX)
Price DECIMAL(18,2)
StockQuantity INT
Category NVARCHAR(100)
ImageUrl NVARCHAR(500)
IsActive BIT
CreatedAt DATETIME2
```

---

## Orders

```sql
Id UNIQUEIDENTIFIER PRIMARY KEY
UserId UNIQUEIDENTIFIER
TotalAmount DECIMAL(18,2)
Status INT
ShippingAddress NVARCHAR(500)
PaymentIntentId NVARCHAR(255)
CreatedAt DATETIME2
PaidAt DATETIME2
```

Status Enum Mapping

```
0 Pending
1 Paid
2 Shipped
3 Delivered
4 Cancelled
```

---

## OrderItems

```sql
Id UNIQUEIDENTIFIER PRIMARY KEY
OrderId UNIQUEIDENTIFIER
ProductId UNIQUEIDENTIFIER
Quantity INT
UnitPrice DECIMAL(18,2)
TotalPrice DECIMAL(18,2)
```

---

## CartItems

```sql
Id UNIQUEIDENTIFIER PRIMARY KEY
UserId UNIQUEIDENTIFIER
ProductId UNIQUEIDENTIFIER
Quantity INT
CreatedAt DATETIME2
```

---

# 🧪 Testing

Run unit tests

```bash
dotnet test
```

---

# 🚢 Deployment

Build Docker image

```bash
docker build -t ecommerce-api .
```

Run containers

```bash
docker-compose up -d
```

View logs

```bash
docker-compose logs -f
```

Stop services

```bash
docker-compose down
```

---

# 🔒 Security

- JWT Authentication
- Password hashing using BCrypt
- Role-based authorization
- Rate limiting
- Input validation
- SQL injection prevention via EF Core
- Secure CORS configuration

---

# ⚡ Performance Optimizations

- Redis caching
- Response caching
- Database indexing
- Pagination
- Async programming
- Connection pooling

---

# 📄 License

MIT License

---

# 👨‍💻 Author

**Jahangir Mustafa**

GitHub  
https://github.com/jahangirm695

LinkedIn  
https://www.linkedin.com/in/jahangir-mustafa-7a0942306/

Email  
jahangirmustafa695@gmail.com

---

⭐ Star this repository if you find it useful.

Built with ❤️ using .NET 8
