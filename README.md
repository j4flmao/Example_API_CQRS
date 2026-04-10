# CQRS JWT OData API

A modern ASP.NET Core Web API implementing CQRS (Command Query Responsibility Segregation) pattern with JWT authentication and OData support.

## Features

- **CQRS Pattern**: Clear separation between Commands and Queries
- **JWT Authentication**: Secure API with Bearer token authentication
- **OData Support**: Advanced querying capabilities with filtering, sorting, and pagination
- **Entity Framework Core**: SQL Server database with migrations
- **MediatR**: Middleware for handling requests/responses
- **FluentValidation**: Input validation
- **Swagger/OpenAPI**: API documentation with authentication support

## Project Structure

```
CQRS_jwt_odata_ex/
├── Domain/                 # Domain entities and interfaces
│   ├── Entities/          # Category, Product, Order, AppUser
│   └── Interfaces/         # IGenericRepository, IUnitOfWork
├── Application/           # Application logic and CQRS handlers
│   ├── Features/          # Feature-based modules (Auth, Categories, Products)
│   │   ├── Auth/
│   │   ├── Categories/
│   │   └── Products/
│   ├── Common/            # Shared utilities (Behaviors, Exceptions, Mappings)
│   └── Interfaces/         # Service interfaces
├── Infrastructure/       # Infrastructure implementations
│   └── Persistence/       # DbContext, Repositories
└── API/                   # Web API layer
    ├── Controllers/       # API endpoints
    └── Program.cs         # Application configuration
```

## API Endpoints

### Authentication
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login and get JWT token | No |

### Categories
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/categories` | Get all categories | No |
| GET | `/api/categories/{id}` | Get category by ID | No |
| POST | `/api/categories` | Create a new category | Yes |
| PUT | `/api/categories/{id}` | Update a category | Yes |
| DELETE | `/api/categories/{id}` | Delete a category | Yes |

### Products
| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/products` | Get all products | No |
| GET | `/api/products/{id}` | Get product by ID | No |
| POST | `/api/products` | Create a new product | Yes |
| PUT | `/api/products/{id}` | Update a product | Yes |
| DELETE | `/api/products/{id}` | Delete a product | Yes |

## Request/Response Examples

### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Response (201 Created)**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "userId": "uuid-string",
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "token": "eyJhbGciOiJIUzI1NiIs..."
  },
  "statusCode": 201
}
```

### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "john@example.com",
  "password": "SecurePassword123"
}
```

**Response (200 OK)**
```json
{
  "success": true,
  "message": "Login successful",
  "data": {
    "userId": "uuid-string",
    "email": "john@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "token": "eyJhbGciOiJIUzI1NiIs..."
  },
  "statusCode": 200
}
```

### Create Category
```http
POST /api/categories
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
Content-Type: application/json

{
  "name": "Electronics",
  "description": "Electronic devices and accessories",
  "imageUrl": "https://example.com/images/electronics.jpg"
}
```

**Response (201 Created)**
```json
{
  "success": true,
  "message": "Category created successfully",
  "data": {
    "id": "uuid-string",
    "name": "Electronics",
    "description": "Electronic devices and accessories",
    "imageUrl": "https://example.com/images/electronics.jpg",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  },
  "statusCode": 201
}
```

### Create Product
```http
POST /api/products
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
Content-Type: application/json

{
  "name": "Laptop Pro 15",
  "description": "High-performance laptop with 15-inch display",
  "price": 1299.99,
  "stockQuantity": 50,
  "imageUrl": "https://example.com/images/laptop.jpg",
  "categoryId": "uuid-string"
}
```

**Response (201 Created)**
```json
{
  "success": true,
  "message": "Product created successfully",
  "data": {
    "id": "uuid-string",
    "name": "Laptop Pro 15",
    "description": "High-performance laptop with 15-inch display",
    "price": 1299.99,
    "stockQuantity": 50,
    "imageUrl": "https://example.com/images/laptop.jpg",
    "categoryId": "uuid-string",
    "categoryName": "Electronics",
    "createdAt": "2024-01-15T10:30:00Z",
    "updatedAt": null
  },
  "statusCode": 201
}
```

### Get All Categories
```http
GET /api/categories
```

**Response (200 OK)**
```json
{
  "success": true,
  "message": "Request successful",
  "data": [
    {
      "id": "uuid-string",
      "name": "Electronics",
      "description": "Electronic devices",
      "imageUrl": "https://example.com/images/electronics.jpg",
      "createdAt": "2024-01-15T10:30:00Z",
      "updatedAt": null
    }
  ],
  "statusCode": 200
}
```

### Error Response
```json
{
  "success": false,
  "message": "Category not found",
  "errors": null,
  "statusCode": 404
}
```

## Configuration

Configure the application in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CQRS_OData_Db;TrustServerCertificate=True;User Id=sa;Password=your_password"
  },
  "Jwt": {
    "Key": "YourSuperSecretKey12345678901234567890",
    "Issuer": "YourIssuer",
    "Audience": "YourAudience",
    "ExpiryMinutes": 60
  }
}
```

## Database Setup

### Step 1: Configure Connection String

Edit `API/appsettings.json` with your SQL Server credentials:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CQRS_OData_Db;TrustServerCertificate=True;User Id=sa;Password=YOUR_PASSWORD"
  }
}
```

Or use Windows Authentication:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=CQRS_OData_Db;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Step 2: Add EF Core Design Package

The API project requires `Microsoft.EntityFrameworkCore.Design` for migrations. It's already included in the project.

### Step 3: Create Migration

Generate the initial migration to create all database tables:

```bash
dotnet ef migrations add InitialCreate --project Infrastructure --startup-project API --output-dir Persistence/Migrations
```

Expected output:
```
Build started...
Build succeeded.
Done. To undo this action, use 'ef migrations remove'
```

### Step 4: Apply Migration to Database

Apply the migration to create/update the database schema:

```bash
dotnet ef database update --project Infrastructure --startup-project API
```

Expected output:
```
Build started...
Build succeeded.
Done. CQRS_OData_Db.dbo.Categories table.
Done. CQRS_OData_Db.dbo.Products table.
Done. CQRS_OData_Db.dbo.Orders table.
Done. CQRS_OData_Db.dbo.OrderItems table.
Done. CQRS_OData_Db.dbo.AspNetUsers table.
Done. CQRS_OData_Db.dbo.AspNetUserRoles table.
Done. CQRS_OData_Db.dbo.AspNet role tables.
```

### Alternative: Enable Automatic Migrations

The API can automatically create the database on startup. Simply run:

```bash
dotnet run --project API
```

EF Core will create the database if it doesn't exist.

### Migration Commands Reference

| Command | Description |
|---------|-------------|
| `dotnet ef migrations add <Name>` | Create a new migration |
| `dotnet ef migrations list` | List all migrations |
| `dotnet ef migrations remove` | Remove the last migration |
| `dotnet ef database update` | Apply all pending migrations |
| `dotnet ef database update <Migration>` | Apply migration up to specified migration |
| `dotnet ef dbcontext info` | Get DbContext information |
| `dotnet ef dbcontext scaffold` | Scaffold a database to DbContext |

### Troubleshooting

**Error: Login failed for user 'sa'**
- Verify SQL Server credentials in connection string
- Ensure SQL Server authentication is enabled
- Check server name (localhost or your server address)

**Error: Cannot open database**
- Create the database first: `CREATE DATABASE CQRS_OData_Db`
- Or use automatic database creation by running the API

**Error: The target database is already in use**
- Close SSMS or other connections to the database
- Or change the database name in connection string

## Running the API

```bash
cd API
dotnet run
```

The API will be available at `https://localhost:5001`

## Swagger Documentation

Access the Swagger UI at: `https://localhost:5001/swagger`

The Swagger UI provides:
- Interactive API documentation
- Request/Response examples
- Test functionality for all endpoints
- JWT token input for authenticated endpoints

## Authentication Flow

1. **Register**: Create a new account via `/api/auth/register`
2. **Login**: Get JWT token via `/api/auth/login`
3. **Authorize**: Add the token to requests:
   ```
   Authorization: Bearer <your-jwt-token>
   ```
4. **Access Protected Routes**: Use authenticated endpoints

## Technologies Used

- ASP.NET Core 9.0
- Entity Framework Core 9.0
- SQL Server
- MediatR
- FluentValidation
- JWT Bearer Authentication
- OData
- Swagger/OpenAPI
- AutoMapper
- Identity

## License

This project is for demonstration purposes.