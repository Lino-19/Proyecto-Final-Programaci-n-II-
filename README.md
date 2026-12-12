# CoralBay Marine — Gestor de Reservas para Excursiones Acuáticas

Proyecto final desarrollado en **Visual Studio 2022 (C# / .NET 8)** bajo **Clean Architecture** y **Arquitectura Distribuida** (Web API REST + Frontend Blazor), conectado a **SQL Server LocalDB**.

## Organización de Carpetas (Clean Architecture)
```text
src/
├── 01_Core/
│   ├── Excursiones.Domain/          (Abstractions, Entities, Enums, Exceptions, Interfaces)
│   └── Excursiones.Application/     (DTOs, Mappers, Services, Validators)
├── 02_Infrastructure/
│   └── Excursiones.Infrastructure/  (Persistence/Context, Persistence/Configurations, Persistence/Seed, Repositories)
└── 03_Presentation/
    ├── Excursiones.Api/             (Controllers, Middleware, appsettings.json)
    └── Excursiones.Web/             (Components/Layout, Components/Modules, Models, Services)
```

## Ejecución Rápida
1. En consola ejecuta `sqllocaldb start MSSQLLocalDB`.
2. Abre `GestorExcursionesAcuaticas.sln` en Visual Studio.
3. Configura **Proyectos de inicio múltiples**: `Excursiones.Api` (**Iniciar**) y `Excursiones.Web` (**Iniciar**).
4. Pulsa **F5**.
