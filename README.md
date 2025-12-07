# Employee Management API - Clean Architecture

A RESTful API built with ASP.NET Core 9.0 following Clean Architecture principles and CQRS pattern using MediatR.

## 🏗️ Architecture

This project demonstrates Clean Architecture implementation with four distinct layers:

```
┌─────────────────────────────────────┐
│         Presentation Layer          │
│        (CleanArchitecture)          │
│    Controllers, Program.cs          │
└─────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│        Application Layer            │
│         (Application)               │
│   Commands, Queries, MediatR        │
└─────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│          Domain Layer               │
│           (Domain)                  │
│   Entities, Interfaces              │
└─────────────────────────────────────┘
                 ↓
┌─────────────────────────────────────┐
│      Infrastructure Layer           │
│       (Infrastructure)              │
│  DbContext, Repositories, EF Core   │
└─────────────────────────────────────┘
```

## ✨ Features

- **Clean Architecture**: Separation of concerns with distinct layers
- **CQRS Pattern**: Command Query Responsibility Segregation using MediatR
- **Repository Pattern**: Data access abstraction
- **Entity Framework Core**: ORM for database operations
- **RESTful API**: Standard HTTP methods for CRUD operations
- **Swagger/OpenAPI**: Interactive API documentation
- **Dependency Injection**: Built-in DI container

## 🚀 Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB or Express)
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository
```powershell
git clone <your-repo-url>
cd CleanArchitecture
```

2. Restore dependencies
```powershell
dotnet restore
```

3. Update database connection string in `appsettings.json`
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your connection string here"
  }
}
```

4. Apply migrations
```powershell
dotnet ef database update --project Infrastructure --startup-project CleanArchitecture
```

5. Run the application
```powershell
dotnet run --project CleanArchitecture
```

6. Navigate to Swagger UI
```
https://localhost:<port>/swagger
```

## 📋 API Endpoints

### Employees

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/employees` | Create a new employee |
| GET | `/api/employees/employees` | Get all employees |
| GET | `/api/employees/employees/{id}` | Get employee by ID |
| PUT | `/api/employees/update-employees/{id}` | Update an employee |
| DELETE | `/api/employees/delete-employees/{id}` | Delete an employee |

### Example Request Body

**POST** `/api/employees`
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "name": "John Doe",
  "email": "john.doe@example.com",
  "phone": "+1234567890"
}
```

## 🏛️ Project Structure

### Domain Layer
- **Entities**: Core business entities (`EmployeeEntity`)
- **Interfaces**: Repository contracts (`IEmployeeRepository`)
- No dependencies on other layers

### Application Layer
- **Commands**: Write operations (`AddEmployeeCommand`, `UpdateEmployeeCommand`, `DeleteEmployeeCommand`)
- **Queries**: Read operations (`GetAllEmployeesQuery`, `GetEmployeeByIdQuery`)
- **Handlers**: MediatR request handlers
- Depends on: Domain

### Infrastructure Layer
- **Data**: Database context (`AppDbContext`)
- **Repositories**: Repository implementations (`EmployeeRepository`)
- **Migrations**: EF Core migrations
- Depends on: Domain, Application

### Presentation Layer
- **Controllers**: API endpoints (`EmployeesController`)
- **Program.cs**: Application configuration and startup
- **DependencyInjection**: Service registration
- Depends on: Application, Infrastructure, Domain

## 🛠️ Technologies

- **ASP.NET Core 9.0**: Web API framework
- **Entity Framework Core**: ORM
- **MediatR**: CQRS implementation
- **Swagger/OpenAPI**: API documentation
- **SQL Server**: Database

## 📦 NuGet Packages

- `Microsoft.EntityFrameworkCore`
- `Microsoft.EntityFrameworkCore.SqlServer`
- `Microsoft.EntityFrameworkCore.Tools`
- `MediatR`
- `Swashbuckle.AspNetCore`

## 🔧 Configuration

Each layer has its own `DependencyInjection.cs` file for service registration:

- **Domain/DependencyInjection.cs**: Domain services
- **Application/DependencyInjection.cs**: MediatR and application services
- **Infrastructure/DependencyInjection.cs**: DbContext and repositories
- **CleanArchitecture/DependencyInjection.cs**: Orchestrates all layer registrations

## 📝 Development

### Adding a New Entity

1. Create entity in `Domain/Entities`
2. Add interface in `Domain/Interfaces`
3. Create commands/queries in `Application`
4. Implement repository in `Infrastructure/Repositories`
5. Add DbSet to `AppDbContext`
6. Create migration
7. Add controller in `CleanArchitecture/Controllers`

### Running Migrations

```powershell
# Add a new migration
dotnet ef migrations add MigrationName --project Infrastructure --startup-project CleanArchitecture

# Update database
dotnet ef database update --project Infrastructure --startup-project CleanArchitecture
```

## 🤝 Contributing

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License.

## 👤 Author

Your Name - [Your GitHub](https://github.com/yourusername)

## 🙏 Acknowledgments

- Clean Architecture by Robert C. Martin
- CQRS Pattern
- MediatR Library
