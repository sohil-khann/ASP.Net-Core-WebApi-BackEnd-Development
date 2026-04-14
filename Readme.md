# Fundoo Notes API

A modern ASP.NET Core Web API project for note-taking application with clean architecture.

## Overview

Fundoo Notes is a RESTful API built with ASP.NET Core 8.0 that provides endpoints for managing notes with features including user authentication, CRUD operations, and data persistence.

## Project Structure

```
Fundoo/
├── Fundoo.slnx           # Solution file
├── Fundoo/               # Main API project
├── Fundoo.Tests/         # Unit test project
├── Tests/                # Integration tests
└── obj/, bin/            # Build outputs (ignored)
```

## Tech Stack

- **Framework:** ASP.NET Core 8.0
- **Language:** C#
- **Testing:** xUnit

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code with C# extension

### Build

```bash
cd Fundoo
dotnet build
```

### Run

```bash
dotnet run
```

### Test

```bash
dotnet test
```

## Configuration

Configure application settings in `appsettings.json` for database connections, authentication, and other settings.

## API Documentation

Once the application is running, access the Swagger UI at `/swagger` for interactive API documentation.