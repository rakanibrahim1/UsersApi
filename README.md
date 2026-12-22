# Users API

A REST API for managing users, built as a learning project.

**Tech:** .NET 10, ASP.NET Core, Entity Framework Core, SQL Server, JWT, Swagger

## Endpoints
| Method | URL | Description |
|---|---|---|
| POST | /api/auth/login | Get a token |
| GET | /api/users | List users |
| GET | /api/users/{id} | Get one user |
| POST | /api/users | Add a user |
| PUT | /api/users/{id} | Update a user |
| DELETE | /api/users/{id} | Delete a user |

All `/api/users` endpoints require a token.

## Run
1. Set your SQL Server name in `appsettings.json`.
2. Run:
```
dotnet user-secrets set "Jwt:Key" "<at least 32 characters>"
dotnet user-secrets set "Admin:Username" "<username>"
dotnet user-secrets set "Admin:Password" "<password>"
dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run
```
3. After running, open http://localhost:5080/swagger on your machine
