# BackendDeveloperNET

Technical Test for .NET Backend Developer

## Project Overview
This project is a simple Employee Management API built with ASP.NET Core 8.0 and Entity Framework Core.
It implements authentication, role-based authorization, and CRUD operations for employees.

## Technologies
- C# 11 / .NET 8.0
- ASP.NET Core 8.0
- Entity Framework Core
- SQL Server
- JWT for authentication

## Features
- Employee CRUD operations (GET, POST, PUT, DELETE)
- Departments management
- Authentication with JWT
- Role-based authorization (Admin/User)
- Bonus calculation using Strategy Pattern
- Position history tracking
- Follows SOLID principles and Clean Architecture

## How to Run
1. Clone the repository:
```bash
git clone https://github.com/juanjaramillozx-pixel/BackendDeveloperNET.git

2. Restaurar paquetes NuGet:
dotnet restore
    3. Configurar appsettings.json:
"ConnectionStrings": {
    "EmployeeDb": "Server=localhost;Database=EmployeeDb;Trusted_Connection=True;"
},
"Jwt": {
    "Key": "TuClaveSecreta",
    "Issuer": "TuIssuer",
    "Audience": "TuAudience",
    "ExpiresMinutes": "60"
}
    4. Ejecutar migraciones y crear la base de datos:
dotnet ef database update
    5. Ejecutar la API:
dotnet run
    6. Acceder a Swagger UI en https://localhost:5001/swagger para probar los endpoints.