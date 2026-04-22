# Quick Start Guide - JWT Auth Starter Kit

Get your JWT Authentication Starter Kit up and running in 5 minutes.

## ⚡ Prerequisites

Before you begin, ensure you have:

- [.NET 8.0+](https://dotnet.microsoft.com/download) installed
- [SQL Server LocalDB](https://docs.microsoft.com/sql/relational-databases/install/sql-server-tool-downloads) installed
- [Git](https://git-scm.com/downloads) installed (for cloning)

## 🚀 Installation Steps

### Step 1: Clone the Repository

```bash
git clone <your-repo-url>
cd jwt-auth-starter-kit
```

### Step 2: Restore Dependencies

```bash
dotnet restore
```

### Step 3: Build the Solution

```bash
dotnet build
```

### Step 4: Configure Database

The project uses SQL Server LocalDB by default. Run migrations:

```bash
dotnet ef database update --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API
```

If you encounter issues, try:

```bash
dotnet ef migrations add InitialCreate --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API
dotnet ef database update --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API
```

### Step 5: Run the Application

```bash
dotnet run --project jwt-auth-starter-kit.API
```

✅ **Success!** The API is now running at `https://localhost:5001`

## 🎯 Testing the API

### Option 1: Swagger UI (Recommended)

1. Open your browser and navigate to: `https://localhost:5001`
2. Click on the **Users** controller
3. Try the **POST /api/users** endpoint:

```json
{
  "username": "testuser",
  "email": "test@example.com",
  "fullName": "Test User",
  "password": "Password123!",
  "phoneNumber": "+1234567890"
}
```

### Option 2: Using cURL

```bash
# Create a new user
curl -X POST https://localhost:5001/api/users \
  -H "Content-Type: application/json" \
  -d '{"username":"john","email":"john@example.com","fullName":"John Doe","password":"Pass123!"}' \
  -k

# List all users
curl https://localhost:5001/api/users -k

# Get a specific user
curl https://localhost:5001/api/users/1 -k
```

> Note: The `-k` flag is needed to accept the self-signed SSL certificate.

## 🛠️ Common Commands

```bash
# Run the application
dotnet run --project jwt-auth-starter-kit.API

# Clean and rebuild
dotnet clean
dotnet build

# Create new migrations
dotnet ef migrations add YourMigrationName --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API

# Update the database
dotnet ef database update --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API

# Reset the database
dotnet ef database drop --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API
dotnet ef database update --project jwt-auth-starter-kit.Infrastructure --startup-project jwt-auth-starter-kit.API
```

## 📦 Project Structure

```
jwt-auth-starter-kit/
├── jwt-auth-starter-kit.API/      # Web API layer with controllers
├── jwt-auth-starter-kit.Application/ # Business logic and DTOs
├── jwt-auth-starter-kit.Domain/     # Entity definitions and interfaces
├── jwt-auth-starter-kit.Infrastructure/ # Database access and repositories
├── README.md                       # Full documentation
└── LICENSE.md                      # License information
```

## 🔑 Available Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/users` | Create a new user |
| GET | `/api/users` | List all users |
| GET | `/api/users/{id}` | Get user by ID |
| PUT | `/api/users/{id}` | Update user |
| DELETE | `/api/users/{id}` | Delete user |
| GET | `/api/users/check-username/{username}` | Check if username exists |
| GET | `/api/users/check-email/{email}` | Check if email exists |

## 🐛 Troubleshooting

| Issue | Solution |
|-------|----------|
| **Port already in use** | Kill process: `netstat -ano \| findstr :5001` then `taskkill /PID <PID> /F` |
| **Database connection error** | Start LocalDB: `sqllocaldb start mssqllocaldb` |
| **HTTPS certificate error** | Use `-k` flag with curl or accept certificate in browser |
| **Build fails** | Run: `dotnet clean && dotnet restore && dotnet build` |
| **Migrations fail** | Delete `Migrations` folder in Infrastructure and recreate |

## 📚 Next Steps

1. Read the full [README.md](README.md) for detailed documentation
2. Explore the [Architecture](README.md#architecture) section to understand the Clean Architecture pattern
3. Customize the JWT configuration in `appsettings.json`
4. Extend the user entity with additional fields
5. Add more endpoints and features

## 🔐 Default Configuration

The API uses these default settings:

- **Base URL**: `https://localhost:5001`
- **JWT Secret**: Configured in `appsettings.json`
- **Token Expiry**: 1 hour (configurable)
- **Database**: SQL Server LocalDB (`mssqllocaldb`)

---

**Congratulations!** 🎉 Your JWT Auth Starter Kit is now running and ready for development.