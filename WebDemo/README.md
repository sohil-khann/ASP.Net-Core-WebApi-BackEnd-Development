# Fundoo Notes Web API

This project is a beginner-friendly `ASP.NET Core Web API` version of Fundoo Notes.
It uses:

- `ASP.NET Core 8`
- `Entity Framework Core` with `SQLite`
- `JWT Authentication`
- `Redis Cache`
- `Session`
- `Swagger`
- `ILogger`
- `NUnit`
- `Postman`

The code is intentionally kept simple so you can follow the flow:

`Controller -> Service -> DbContext -> Database`

## Features Included

- User registration
- User login
- Forgot password
- Reset password
- Notes CRUD
- Archive note
- Trash note
- Recover note
- Labels
- Reminders
- Collaborators
- Invite collaborator by email
- Session tracking
- Redis caching for notes and session data
- Swagger UI
- API request logging

## Project Structure

- `Controllers` - API endpoints
- `Services` - business logic
- `Data` - EF Core `DbContext`
- `Models` - database entities
- `DTOs` - request and response models
- `Helpers` - JWT and claim helpers
- `Middleware` - request logging middleware
- `Settings` - strongly typed config classes

## Prerequisites

Install these before running:

- `.NET 8 SDK`
- `Redis Server`
- `Visual Studio 2022` or `VS Code`

Optional:

- SMTP email account for real email sending

## Configuration

Main configuration is in [appsettings.json](/d:/Acess%20meditech/Demo/WebDemo/appsettings.json).

Important sections:

### Connection Strings

- `DefaultConnection` uses local SQLite database file: `fundoonotes.db`
- `Redis` uses local redis server: `localhost:6379`

### JWT

You can change:

- `Key`
- `Issuer`
- `Audience`
- `ExpireMinutes`

### Email

If you want forgot-password email and collaborator invite email to work for real, update:

- `FromEmail`
- `FromPassword`
- `Host`
- `Port`
- `EnableSsl`

If SMTP is not configured correctly, the API will still run, but email sending may fail and will be logged.

## How To Run

### 1. Restore packages

```powershell
dotnet restore
```

### 2. Build the project

```powershell
dotnet build
```

### 3. Apply database migration

```powershell
dotnet ef database update
```

### 4. Start Redis

Make sure local Redis is running on:

```text
localhost:6379
```

### 5. Run the API

```powershell
dotnet run
```

### 6. Open Swagger

After running, open:

```text
https://localhost:xxxx/swagger
```

Use the actual port shown in terminal output.

## Database

This project uses `Code First`.

At startup, the app calls `Database.Migrate()` and applies code-first migrations.

Database file:

- `fundoonotes.db`

Migration files:

- [Migrations\20260311083122_InitialCreate.cs](/d:/Acess%20meditech/Demo/WebDemo/Migrations/20260311083122_InitialCreate.cs)
- [Migrations\AppDbContextModelSnapshot.cs](/d:/Acess%20meditech/Demo/WebDemo/Migrations/AppDbContextModelSnapshot.cs)

## Authentication Flow

### Register

`POST /api/auth/register`

### Login

`POST /api/auth/login`

Login returns a JWT token.

Use that token in Swagger or Postman:

```text
Authorization: Bearer your-jwt-token
```

## Main API Endpoints

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`
- `POST /api/auth/forgot-password`
- `POST /api/auth/reset-password`

### Notes

- `POST /api/notes`
- `GET /api/notes`
- `GET /api/notes/{noteId}`
- `PUT /api/notes/{noteId}`
- `DELETE /api/notes/{noteId}`
- `PATCH /api/notes/{noteId}/archive`
- `PATCH /api/notes/{noteId}/trash`
- `PATCH /api/notes/{noteId}/recover`

### Reminders

- `POST /api/notes/{noteId}/reminders`
- `DELETE /api/notes/{noteId}/reminders/{reminderId}`

### Labels

- `POST /api/labels`
- `GET /api/labels`
- `POST /api/notes/{noteId}/labels`
- `DELETE /api/notes/{noteId}/labels/{labelId}`

### Collaborators

- `POST /api/notes/{noteId}/collaborators`
- `DELETE /api/notes/{noteId}/collaborators/{collaboratorId}`

### Session

- `GET /api/session`

## Logging

Every request and response is logged using custom middleware:

- request method
- request path
- response status code

Middleware file:

[RequestLoggingMiddleware.cs](/d:/Acess%20meditech/Demo/WebDemo/Middleware/RequestLoggingMiddleware.cs)

## Testing

### Postman

Import this file into Postman:

- [FundooNotes.postman_collection.json](/d:/Acess%20meditech/Demo/WebDemo/FundooNotes.postman_collection.json)

### NUnit

Run controller tests with:

```powershell
dotnet test
```

Test project:

- [WebDemo.Tests.csproj](/d:/Acess%20meditech/Demo/WebDemo/WebDemo.Tests/WebDemo.Tests.csproj)

## Beginner Notes

- Controllers only receive requests and return responses.
- Services contain the main logic.
- `AppDbContext` talks to the database.
- `DTOs` are used to receive data from API requests.
- `Models` are database tables.
- `ClaimHelper` reads the logged-in user id from the JWT token.
- `CacheService` stores notes and session data in Redis.

## Important Runtime Notes

- Redis must be running for cache-based features to work correctly.
- SMTP settings must be valid for real email sending.
- This project uses simple code for learning, not production-grade security hardening.
- Forgot password currently returns the reset token in API response for learning/demo flow.

## Useful Files

- [Program.cs](/d:/Acess%20meditech/Demo/WebDemo/Program.cs)
- [AppDbContext.cs](/d:/Acess%20meditech/Demo/WebDemo/Data/AppDbContext.cs)
- [AuthController.cs](/d:/Acess%20meditech/Demo/WebDemo/Controllers/AuthController.cs)
- [NotesController.cs](/d:/Acess%20meditech/Demo/WebDemo/Controllers/NotesController.cs)

## Quick Learning Flow

If you want to understand the project step by step, read in this order:

1. [Program.cs](/d:/Acess%20meditech/Demo/WebDemo/Program.cs)
2. [AuthController.cs](/d:/Acess%20meditech/Demo/WebDemo/Controllers/AuthController.cs)
3. [AuthService.cs](/d:/Acess%20meditech/Demo/WebDemo/Services/AuthService.cs)
4. [AppDbContext.cs](/d:/Acess%20meditech/Demo/WebDemo/Data/AppDbContext.cs)
5. [NotesController.cs](/d:/Acess%20meditech/Demo/WebDemo/Controllers/NotesController.cs)
6. [NoteService.cs](/d:/Acess%20meditech/Demo/WebDemo/Services/NoteService.cs)
