README.md

# CreditCardService

CreditCardService is a .NET 8 Web API for managing credit card holders and their accounts. It demonstrates clean architecture principles, CQRS with MediatR, and object mapping with AutoMapper.

## Features

- Manage credit card holders (CRUD operations)
- CQRS pattern using MediatR
- Entity Framework Core with SQLite
- AutoMapper for DTO/entity mapping
- Swagger/OpenAPI documentation

## Technologies Used

- [.NET 8.0](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [ASP.NET Core Web API](https://learn.microsoft.com/en-us/aspnet/core/web-api/)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [SQLite](https://www.sqlite.org/index.html)
- [MediatR](https://github.com/jbogard/MediatR)
- [AutoMapper](https://automapper.org/)
- [Swagger (Swashbuckle)](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Git](https://git-scm.com/)

### Clone the Repository

```
git clone <your-repo-url> cd <repo-folder>
```

### Build the Project

```
dotnet build
```

### Run the API

```
dotnet run --project src/CreditCardService/CreditCardService.WebApi
```

The API will be available at `https://localhost:5001` (or as configured).

### API Documentation

Swagger UI is available in development mode at:

```
https://localhost:5001/swagger
```

## Project Structure

- `CreditCardService.WebApi` - ASP.NET Core Web API project
- `CreditCardService.Core` - Core business logic and interfaces
- `CreditCardService.Infra.Persist` - Data access and EF Core context
- `CreditCardService.Domain` - Domain entities and DTOs

## Useful Commands

- **Restore packages:**  
  `dotnet restore`
- **Build solution:**  
  `dotnet build`
- **Run API:**  
  `dotnet run --project src/CreditCardService/CreditCardService.WebApi`
- **Apply migrations (if needed):**  
  `dotnet ef database update --project src/CreditCardService/CreditCardService.Infra.Persist`

## Notes

- The default database is SQLite and will be created as `creditcard.db` in the project directory.
- Update the connection string in `appsettings.json` if you wish to use a different database.

## License

This project is licensed under the MIT License.


