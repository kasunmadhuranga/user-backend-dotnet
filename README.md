# User Backend - .NET Core

A user microservice built with .NET Core 8.0, Entity Framework, and JWT authentication.

## Features

- User registration and authentication
- JWT access and refresh tokens
- PostgreSQL database integration
- Swagger API documentation
- Password hashing with BCrypt
- CORS enabled

## Prerequisites

- .NET 8.0 SDK
- PostgreSQL database

## Installation

```bash
git clone https://github.com/kasunmadhuranga/user-backend-dotnet.git
cd user-backend-dotnet
dotnet restore
```

## Configuration

Update `appsettings.json` with your database connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MyDatabase;Username=your_username;Password=your_password"
  },
  "JWT": {
    "Secret": "your-jwt-secret-key"
  }
}
```

## Running the Application

```bash
dotnet run
```

The API will be available at:
- **API**: http://localhost:3003
- **Swagger**: http://localhost:3003/swagger

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/refresh` - Refresh access token
- `POST /api/auth/logout` - User logout

### Users
- `POST /api/users` - Create new user
- `GET /api/users` - Get all users (protected)
- `GET /api/users/{id}` - Get user by ID (protected)

## Example Usage

### Create User
```bash
curl -X POST http://localhost:3003/api/users \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "password123",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

### Login
```bash
curl -X POST http://localhost:3003/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "user@example.com",
    "password": "password123"
  }'
```

## Technologies Used

- .NET Core 8.0
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- BCrypt for password hashing
- Swagger/OpenAPI

## License

MIT License