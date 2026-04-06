# Vivienda Platform

Base inicial de la plataforma multi-tenant construida con `Oqtane`, `Blazor` y `.NET 10`.

## Estructura

- `Client`: interfaz Blazor WebAssembly
- `Server`: host ASP.NET Core y runtime de Oqtane
- `Shared`: contratos y modelos compartidos

## Requisitos

- `.NET SDK 10.0.103` o compatible

## Primer arranque

1. Restaurar dependencias:

```bash
dotnet restore Vivienda.Platform.slnx
```

2. Compilar:

```bash
dotnet build Vivienda.Platform.slnx
```

3. Ejecutar el servidor:

```bash
cd Server
dotnet run --no-build
```

4. Abrir la URL configurada en `Server/Properties/launchSettings.json`.

En el primer inicio, Oqtane mostrará el instalador para escoger la base de datos y crear el usuario host.

## Notas de arquitectura

- La solución está pensada para evolucionar hacia una plataforma `multi-tenant`.
- Oqtane administrará portales, páginas, módulos, temas y seguridad.
- La base de datos del portal debe mantenerse separada de las bases de datos de dominio por tenant.
- En local podemos iniciar con `SQLite` para velocidad; para ambientes reales la meta es `PostgreSQL`.
- La traduccion del video/reunion a decisiones tecnicas del proyecto esta documentada en `ARCHITECTURE-VIVENTA.md`.
