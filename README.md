# Polaper.Open.Id

Implementación de ejemplo de **OAuth 2.0 / OpenID Connect** en .NET 10 con:

- Servidor de autorización (`AuthServer`)
- API protegida con JWT (`SampleApi`)
- Cliente web OpenID Connect (`SampleWebClient`)
- Panel de administración (`AdminPanel`)
- Biblioteca compartida de entidades/infraestructura (`Polaper.OpenId.Shared`)

## Estructura del repositorio

- `src/AuthServer` - Servidor de identidad (OpenIddict + EF Core + SQLite)
- `src/SampleApi` - API mínima protegida por bearer token
- `src/SampleWebClient` - Cliente MVC con autenticación OpenID Connect (Authorization Code + PKCE)
- `src/AdminPanel` - Panel Blazor Server para gestión y sesión administrativa
- `src/Polaper.OpenId.Shared` - Modelos, DbContext y utilidades compartidas

## Requisitos

- .NET SDK 10
- Certificado HTTPS de desarrollo:

```bash
dotnet dev-certs https --trust
```

## Configuración por defecto

- Base de datos SQLite: `polaper-openid.db` (ruta relativa al ejecutar los proyectos)
- Authority/Issuer del servidor: `https://localhost:7154`
- API protegida: `https://localhost:7197`
- Cliente web: `https://localhost:7078`
- Admin panel: `https://localhost:7008`

## Ejecución rápida

Ejecutar cada proyecto en una terminal distinta (orden recomendado):

```bash
dotnet run --project src/AuthServer/AuthServer.csproj
```

```bash
dotnet run --project src/SampleApi/SampleApi.csproj
```

```bash
dotnet run --project src/SampleWebClient/SampleWebClient.csproj
```

```bash
dotnet run --project src/AdminPanel/AdminPanel.csproj
```

## Flujo de prueba recomendado

1. Abrir el cliente web (`SampleWebClient`).
2. Iniciar sesión contra `AuthServer`.
3. Consumir el endpoint protegido de `SampleApi` desde el cliente.
4. (Opcional) Entrar en `AdminPanel` para gestión administrativa.

## Endpoints útiles

### SampleApi

- `GET /api/ping` - público
- `GET /api/protected` - requiere token
- `GET /health` - health check

## Stack tecnológico

- ASP.NET Core (.NET 10)
- OpenIddict
- Entity Framework Core + SQLite
- Blazor Server (AdminPanel)
- ASP.NET Core MVC (SampleWebClient)
