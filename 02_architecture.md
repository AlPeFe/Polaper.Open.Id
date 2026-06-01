# Arquitectura

## Estilo
Clean Architecture ligera (sin sobre-ingeniería)

## Componentes

### AuthServer
- OpenIddict Authorization Server
- EF Core + SQLite
- Endpoints OAuth2/OIDC
- Login UI básico

### Admin Panel (Blazor Server)
- CRUD de clientes M2M
- CRUD de usuarios
- Gestión de scopes
- Gestión de estado de clientes

### API Resource Server
- APIs protegidas con JWT Bearer
- Validación de tokens emitidos por AuthServer

## Flujo Web (PKCE)
Browser -> /authorize -> login -> code -> /token -> JWT -> API

## Flujo M2M
Service A -> /token (client_credentials) -> JWT -> Service B
