# PinPredict OMS Assessment

This repository contains a clean architecture scaffold for the PinPredict order management system assessment.

## Projects

- `src/Domain`: domain model and business rules.
- `src/Application`: use cases, orchestration, and infrastructure-facing contracts.
- `src/Infrastructure`: persistence, messaging, exchange simulation, and external integrations.
- `src/Endpoint`: executable composition root for demos and local runs.
- `tests/Domain.UnitTests`: domain behavior tests.
- `tests/Application.UnitTests`: application behavior tests.
- `database`: MySQL/grate scripts for OMS persistence and reference data.

## Application Patterns

- Commands inherit from `BaseCommand<TResponse>` and return `ErrorOr<TResponse>` through MediatR.
- `BasePipelineBehavior<TRequest, TResponse>` provides centralized command logging, exception handling, and basic metrics.
- `ValidationPipelineBehavior<TRequest, TResponse>` runs FluentValidation validators and returns `ErrorOr` validation errors before handlers execute.
- Order command slices live under `src/Application/Commands`; application service/store contracts live under `src/Application/Services`.

## Commands

```powershell
dotnet build .\PinPredictAssessment.slnx
dotnet test .\PinPredictAssessment.slnx
dotnet run --project .\src\Endpoint\PinPredict.Oms.Endpoint.csproj
```

Service tests hit local infrastructure:

```powershell
$env:PINPREDICT_OMS_DATABASE_CONNECTION_STRING = "Server=localhost;Port=3307;Database=Oms;User ID=root;Password=pinpredict;"
dotnet test .\tests\ServiceTests\PinPredict.Oms.ServiceTests.csproj
```

## Local Infrastructure

Docker Compose starts MySQL and runs one grate migration root:

- `database/Grate`: creates and migrates the `Oms` and `OmsRefs` MySQL schemas.
- `Oms`: OMS tables, stored procedures, and the single grate migration history.
- `OmsRefs`: enum and reference lookup tables.

Copy `.env.example` to `.env` if you want to change the local root password or host port. Then run:

```powershell
docker compose up
```

The MySQL container is exposed on `localhost:3307` by default. To reset the local schemas and migration history:

```powershell
docker compose down -v
```
