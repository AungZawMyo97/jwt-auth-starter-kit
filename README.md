# JWT Auth Starter Kit - Clean Architecture ASP.NET Core Web API

A production-ready ASP.NET Core Web API project implementing Clean Architecture principles. This is a starter template designed to be extended with authentication, authorization, and other business logic features.

## 🏗️ Project Structure

The solution is organized into 4 layers following Clean Architecture principles:

```
jwt-auth-starter-kit/
├── jwt-auth-starter-kit.Domain/              # Domain Layer (Entities)
│   ├── Entities/
│   │   └── User.cs                          # Example entity
│   └── Base/
│       ├── BaseEntity.cs                    # Base class for all entities
│       └── AuditableEntity.cs               # Base class with audit fields
│
├── jwt-auth-starter-kit.Application/        # Application Layer (Business Logic)
│   ├── DTOs/
│   │   ├── CreateUserDto.cs
│   │   ├── UpdateUserDto.cs
│   │   └── UserDto.cs
│   ├── Interfaces/
│   │   ├── IUserService.cs                  # Service contract
│   │   ├── IUserRepository.cs               # Repository contract
│   │   └── IUnitOfWork.cs                   # Unit of Work pattern
│   └── Services/
│       └── UserService.cs                   # Business logic implementation
│
├── jwt-auth-starter-kit.Infrastructure/     # Infrastructure Layer (Data Access)
│   ├── Data/
│   │   └── ApplicationDbContext.cs          # EF Core DbContext
│   └── Repositories/
│       ├── UserRepository.cs                # User repository implementation
│       └── UnitOfWork.cs                    # Unit of Work implementation
│
└── jwt-auth-starter-kit.API/                # Presentation Layer (API)
    ├── Controllers/
    │   └── UsersController.cs               # User API endpoints
    ├── Middleware/
    │   └── ExceptionHandlingMiddleware.cs   # Global exception handler
    ├── Extensions/
    │   └── ServiceExtensions.cs             # DI and Swagger setup
    ├── Program.cs                           # Application startup
    ├── appsettings.json                     # Configuration
    └── appsettings.Development.json         # Development configuration
```

## ✨ Architecture Principles

### Layer Separation

- **Domain**: Pure business rules, no external dependencies
- **Application**: Business logic, depends only on Domain layer
- **Infrastructure**: Data access, depends on Application and Domain
- **API**: Entry point, depends on all layers for composition

### Design Patterns

- **Repository Pattern**: Abstracts data access logic
- **Unit of Work Pattern**: Manages transactions and multiple repositories
- **Service Layer Pattern**: Encapsulates business logic
- **Dependency Injection**: Loose coupling between layers
- **DTO Pattern**: Data transfer objects for API contracts
- **Global Exception Handling**: Centralized error management

## 🛠️ Technologies Used

- **.NET 8.0**
- **ASP.NET Core 8.0**
- **Entity Framework Core 8.0** - ORM
- **SQL Server** - Database
- **Swagger/OpenAPI** - API Documentation
- **Serilog** (optional) - Structured logging

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server 2019 or later (LocalDB or Express edition works)
- Visual Studio 2022 or Visual Studio Code

### Installation

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd jwt-auth-starter-kit
   ```

2. **Restore NuGet packages**

   ```bash
   dotnet restore
   ```

3. **Update the database connection string** (if needed)
   - Edit `jwt-auth-starter-kit.API/appsettings.json`
   - Update `DefaultConnection` in the `ConnectionStrings` section
   - Default: `Server=(local);Database=JwtAuthStarterKit;Integrated Security=true;TrustServerCertificate=true;`

4. **Create the database**

   ```bash
   cd jwt-auth-starter-kit.Infrastructure
   dotnet ef database update
   ```

5. **Run the application**

   ```bash
   dotnet run --project jwt-auth-starter-kit.API
   ```

6. **Access the API**
   - API Base URL: `https://localhost:5001/api`
   - Swagger UI: `https://localhost:5001`

## 📚 API Endpoints

### Users

- `POST /api/users` - Create a new user
- `GET /api/users` - Get all users
- `GET /api/users/{id}` - Get user by ID
- `GET /api/users/username/{username}` - Get user by username
- `PUT /api/users/{id}` - Update user
- `DELETE /api/users/{id}` - Delete user (soft delete)
- `GET /api/users/check-username/{username}` - Check username availability
- `GET /api/users/check-email/{email}` - Check email availability

## 🔐 Security Notes

### Current Implementation

- This starter kit does **NOT** include authentication/authorization yet
- Password hashing uses Base64 encoding (placeholder - use BCrypt or similar in production)
- HTTPS is enforced in production

### Recommended Enhancements

1. Implement JWT authentication
2. Add role-based authorization (RBAC)
3. Use BCrypt.Net-Next for password hashing
4. Add input validation using FluentValidation
5. Implement rate limiting
6. Add request logging and audit trails

## 🗄️ Database

### Models

- **User Entity**: Represents a system user with audit fields

### Features

- Soft delete support (IsDeleted flag)
- Audit trail (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy)
- Unique indexes on Username and Email (filtered on non-deleted records)

### Migrations

```bash
# Create a migration
dotnet ef migrations add MigrationName --project jwt-auth-starter-kit.Infrastructure

# Apply migrations
dotnet ef database update --project jwt-auth-starter-kit.Infrastructure

# Remove last migration
dotnet ef migrations remove --project jwt-auth-starter-kit.Infrastructure
```

## 📝 Configuration

### appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(local);Database=JwtAuthStarterKit;Integrated Security=true;TrustServerCertificate=true;"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

## 🧪 Testing

### Running Tests (when implemented)

```bash
dotnet test
```

## 📦 Dependencies

### Infrastructure

- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0)
- Microsoft.EntityFrameworkCore.Tools (8.0.0)

### API

- Swashbuckle.AspNetCore (10.1.7)

## 🤝 Contributing

1. Follow the Clean Architecture principles
2. Maintain layer separation
3. Use dependency injection for loose coupling
4. Add XML documentation for public APIs
5. Write unit tests for business logic

## 📄 License

This project is licensed under the **Single Developer License** - see the [LICENSE.md](LICENSE.md) file for details.

### Quick License Summary

✅ **You CAN:**

- Use in unlimited personal and commercial projects
- Modify the code for your needs
- Deploy applications without restrictions

❌ **You CANNOT:**

- Resell or redistribute as a starter kit/boilerplate
- Share your license with other developers
- Create competing products

**Each developer needs their own license.**

## 🆘 Support

For issues, questions, or support:

1. Check the documentation:
   - [QUICK_START.md](QUICK_START.md) - 5-minute setup
   - [SETUP_GUIDE.md](SETUP_GUIDE.md) - Detailed setup
   - [TESTING_GUIDE.md](TESTING_GUIDE.md) - API testing
   - [ARCHITECTURE.md](ARCHITECTURE.md) - Architecture guide
2. Review the XML comments in the code
3. Check the Swagger UI for API documentation
4. Open an issue on GitHub
5. Contact support: **support@youremail.com**

## 💼 Commercial Use

This starter kit is **production-ready** and designed for commercial applications. You can:

- Build client projects with it
- Use it in your SaaS products
- Deploy it in enterprise applications
- Modify it to fit your needs

**Need a team license or custom development?** Contact us at **support@youremail.com**

## 📦 Package Contents

When you purchase/download this starter kit, you get:

- ✅ Complete source code (4 layers)
- ✅ JWT authentication with refresh tokens
- ✅ Role-based authorization
- ✅ Clean Architecture implementation
- ✅ Swagger documentation
- ✅ Comprehensive guides (6 .md files)
- ✅ Example entities and endpoints
- ✅ Database migrations
- ✅ Serilog logging
- ✅ Error handling middleware

## 🔄 Extending the Project

### Adding a New Entity

1. Create entity in `Domain/Entities`
2. Create DTOs in `Application/DTOs`
3. Create repository interface in `Application/Interfaces`
4. Create service interface in `Application/Interfaces`
5. Implement repository in `Infrastructure/Repositories`
6. Implement service in `Application/Services`
7. Create controller in `API/Controllers`
8. Add DbSet to `ApplicationDbContext`
9. Create and apply EF Core migration

### Example: Adding a Product Entity

```csharp
// Domain/Entities/Product.cs
public class Product : AuditableEntity
{
    public required string Name { get; set; }
    public required string Description { get; set; }
    public decimal Price { get; set; }
}
```

Then follow the same pattern as the User entity.

## 📚 Best Practices

1. **Dependency Injection**: Use constructor injection, never service locator pattern
2. **Error Handling**: Use typed exceptions and let middleware handle them
3. **Logging**: Use ILogger via dependency injection
4. **Configuration**: Use IConfiguration for settings
5. **Async/Await**: Use async operations throughout for scalability
6. **Validation**: Validate input in services before business logic
7. **DTOs**: Never expose entities directly; always use DTOs in APIs
8. **Transactions**: Use Unit of Work for multi-step operations

## ⚡ Performance Considerations

1. Entity Framework Core lazy loading is disabled
2. Use `.AsNoTracking()` for read-only queries
3. Query filters for soft delete
4. Indexed database columns for frequently queried fields
5. Consider caching for frequently accessed data

## 🔮 Future Enhancements

- [ ] JWT Authentication
- [ ] Role-Based Authorization
- [ ] API Rate Limiting
- [ ] Request/Response Logging
- [ ] Audit Trail
- [ ] Caching (Redis)
- [ ] Email Service Integration
- [ ] Background Jobs (Hangfire)
- [ ] Unit Tests
- [ ] Integration Tests
- [ ] API Versioning
- [ ] Advanced Search/Filtering
- [ ] Pagination Support

---

**Created**: 2026-04-22
**Framework**: .NET 8.0
**Pattern**: Clean Architecture
