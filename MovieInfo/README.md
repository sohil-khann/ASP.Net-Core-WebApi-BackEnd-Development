# Movie Information Aggregator API

ASP.NET Core Web API that combines local movie CRUD operations with external OMDb API lookups using `IHttpClientFactory` typed clients.

## Features

- Local movie data store with CRUD-style endpoints (`GET`, `POST`, `DELETE`)
- External OMDb integration through a typed `HttpClient`
- Aggregated search (`local + external`) in one response
- Incoming middleware for request logging and centralized exception handling
- Outgoing middleware (`DelegatingHandler`) for external HTTP call logging
- Clean separation of `Models`, `DTOs`, `Services`, `Controllers`, and `Middleware`
- OpenAPI document exposure in development

## Tech Stack

- .NET `10.0`
- ASP.NET Core Web API
- `IHttpClientFactory` (typed clients)
- Built-in dependency injection
- Custom middleware pipeline

## Project Structure

```text
MovieInfo/
|-- Controllers/
|   |-- MoviesController.cs
|   `-- ExternalController.cs
|-- Models/
|   |-- Movie.cs
|   `-- ExternalMovieDto.cs
|-- DTOs/
|   |-- MovieDto.cs
|   |-- MovieCreateDto.cs
|   `-- MovieSearchResponseDto.cs
|-- Services/
|   |-- IMovieService.cs
|   |-- MovieService.cs
|   |-- IExternalMovieService.cs
|   `-- ExternalMovieService.cs
|-- Middleware/
|   |-- ErrorHandlingMiddleware.cs
|   `-- RequestLoggingMiddleware.cs
|-- Handlers/
|   `-- OutgoingRequestLoggingHandler.cs
|-- Program.cs
|-- appsettings.json
|-- MovieInfo.http
`-- NuGet.Config
```

## Request Flow

1. Client calls API endpoint.
2. `ErrorHandlingMiddleware` wraps the entire request for centralized exception response.
3. `RequestLoggingMiddleware` logs incoming request and completion status/timing.
4. Controller delegates logic to service layer.
5. For external calls, typed `HttpClient` runs through `OutgoingRequestLoggingHandler`.
6. OMDb response is mapped to DTO/model response.
7. API returns normalized JSON payload.

## Configuration

`appsettings.json`

```json
{
  "ExternalMovieApi": {
    "BaseUrl": "http://www.omdbapi.com/",
    "ApiKey": "9144362e"
  }
}
```

Notes:
- `BaseUrl` must be the root OMDb URL, not a full query string URL.
- `ExternalMovieService` appends `apikey` to every OMDb request automatically.
- For production, move API keys to user-secrets, environment variables, or a secret vault.

## Dependency Injection Setup

Configured in `Program.cs`:

- `IMovieService` -> `MovieService` (`Singleton`)
- `OutgoingRequestLoggingHandler` (`Transient`)
- Typed client registration:
  - `IExternalMovieService` -> `ExternalMovieService`
  - Base address from config
  - 10-second timeout
  - Outgoing logging handler attached

## Middleware Setup

Order in `Program.cs`:

1. `app.UseMiddleware<ErrorHandlingMiddleware>()`
2. `app.UseMiddleware<RequestLoggingMiddleware>()`
3. `app.UseHttpsRedirection()`
4. `app.MapControllers()`

Why this order:
- Error middleware is first so it can catch unhandled exceptions from the full pipeline.
- Logging middleware records both successful and failed request outcomes.

## Endpoints

### 1) Get all local movies

- Method: `GET`
- Route: `/api/movies`

Response `200 OK`:

```json
[
  {
    "id": 1,
    "title": "Inception",
    "genre": "Sci-Fi",
    "year": 2010
  }
]
```

### 2) Get local movie by id

- Method: `GET`
- Route: `/api/movies/{id}`

Response:
- `200 OK` with movie DTO
- `404 Not Found` if id does not exist

### 3) Aggregated search (local + external)

- Method: `GET`
- Route: `/api/movies/search?query={text}`

Response `200 OK`:

```json
{
  "query": "inception",
  "localResults": [
    {
      "id": 1,
      "title": "Inception",
      "genre": "Sci-Fi",
      "year": 2010
    }
  ],
  "externalResults": [
    {
      "imdbID": "tt1375666",
      "Title": "Inception",
      "Year": "2010",
      "Type": "movie",
      "Poster": "https://...",
      "Plot": null
    }
  ]
}
```

### 4) Create local movie

- Method: `POST`
- Route: `/api/movies`

Request body:

```json
{
  "title": "The Matrix",
  "genre": "Sci-Fi",
  "year": 1999
}
```

Validation (`MovieCreateDto`):
- `title` required, max length 200
- `genre` required, max length 100
- `year` range 1888..3000

Response:
- `201 Created` with created movie
- `400 Bad Request` if validation fails

### 5) Delete local movie

- Method: `DELETE`
- Route: `/api/movies/{id}`

Response:
- `204 No Content` if deleted
- `404 Not Found` if id does not exist

### 6) Get external movie by name

- Method: `GET`
- Route: `/api/external/{name}`

Response:
- `200 OK` with external movie details
- `404 Not Found` with message if no result

## Sample cURL Commands

```bash
# Get all local movies
curl -X GET "http://localhost:5018/api/movies"

# Get movie by id
curl -X GET "http://localhost:5018/api/movies/1"

# Aggregated search
curl -X GET "http://localhost:5018/api/movies/search?query=interstellar"

# Create movie
curl -X POST "http://localhost:5018/api/movies" \
  -H "Content-Type: application/json" \
  -d "{\"title\":\"The Matrix\",\"genre\":\"Sci-Fi\",\"year\":1999}"

# Delete movie
curl -X DELETE "http://localhost:5018/api/movies/2"

# External by name
curl -X GET "http://localhost:5018/api/external/Interstellar"
```

## Run Locally

Prerequisites:
- .NET SDK 10.0+

Commands:

```bash
dotnet restore --configfile NuGet.Config
dotnet build --configfile NuGet.Config
dotnet run
```

Default local URLs are defined in `Properties/launchSettings.json`.

## OpenAPI

In development, OpenAPI JSON is mapped by `app.MapOpenApi()`.

Typical endpoint:

- `GET /openapi/v1.json`

## Data and Persistence Notes

- Local movie data is in-memory only (`MovieService`).
- Seeded data is recreated on app restart.
- No database is used in current implementation.

## Error Handling Behavior

Unhandled exceptions return:

```json
{
  "error": "An unexpected error occurred.",
  "traceId": "..."
}
```

Status code: `500 Internal Server Error`

## Logging Behavior

Incoming logs:
- HTTP method
- request path
- status code
- elapsed time

Outgoing logs:
- external HTTP method
- request URI
- response status code
- elapsed time

## Extending the Project

- Replace in-memory `MovieService` with EF Core + SQL Server/PostgreSQL
- Add `PUT /api/movies/{id}` for update support
- Add resilience policies (retry/circuit breaker/timeout) on typed client
- Add authentication/authorization for write operations
- Add integration tests for controller + external API mock scenarios

## Testing with Included HTTP File

Use `MovieInfo.http` in VS Code/Rider/Visual Studio REST client support to execute prebuilt requests quickly.

## Security Note

The current API key is stored in `appsettings.json` for convenience. For real deployments, store secrets in secure configuration providers and never commit real secrets to source control.
