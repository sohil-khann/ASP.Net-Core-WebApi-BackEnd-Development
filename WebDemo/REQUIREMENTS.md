# Requirements To Run Fundoo Notes API

## Software Requirements

- Windows, Linux, or macOS
- `.NET 8 SDK`
- `Redis Server`
- Any API client:
  - `Swagger`
  - `Postman`

## Project Dependencies

These NuGet packages are used by the project:

- `BCrypt.Net-Next`
- `Microsoft.AspNetCore.Authentication.JwtBearer`
- `Microsoft.EntityFrameworkCore.Design`
- `Microsoft.EntityFrameworkCore.Sqlite`
- `Microsoft.Extensions.Caching.StackExchangeRedis`
- `Swashbuckle.AspNetCore`

## Runtime Requirements

### 1. SQLite

No separate installation is required.
The project creates `fundoonotes.db` automatically in the project folder.

### 2. Redis

Local Redis must be running on:

```text
localhost:6379
```

### 3. Email Configuration

Update email values in [appsettings.json](/d:/Acess%20meditech/Demo/WebDemo/appsettings.json):

- `FromEmail`
- `FromPassword`
- `Host`
- `Port`
- `EnableSsl`

This is required only if you want real email sending.

## Minimum Steps To Run

```powershell
dotnet restore
dotnet build
dotnet ef database update
dotnet run
```

Then open Swagger in browser.

## Test Requirements

To run unit tests:

```powershell
dotnet test
```

To test APIs manually:

- import [FundooNotes.postman_collection.json](/d:/Acess%20meditech/Demo/WebDemo/FundooNotes.postman_collection.json) into Postman
- or use Swagger

## Recommended Setup For Learning

- Run the API from Visual Studio
- Keep Swagger open to test endpoints
- Register one user
- Login and copy JWT token
- Test note APIs one by one
- Start Redis before testing cache and session endpoints

## Current API Requirements

To use protected APIs, you must first:

1. Register user
2. Login user
3. Copy JWT token
4. Pass token in `Authorization` header

Example:

```text
Bearer your-jwt-token
```
