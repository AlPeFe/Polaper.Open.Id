# Requisitos del sistema

## Stack tecnológico
- .NET 10
- OpenIddict
- Blazor Server (Admin Panel)
- EF Core
- SQLite

## Requisitos funcionales

### RF1 - Autenticación web
El sistema debe permitir login de usuarios mediante Authorization Code Flow + PKCE para aplicaciones web (Blazor/Razor).

### RF2 - Autorización API
El sistema debe emitir JWT accesibles para APIs protegidas.

### RF3 - M2M
El sistema debe soportar Client Credentials Flow para comunicación entre servicios.

### RF4 - Admin Panel
Debe permitir:
- Crear clientes OAuth (Applications)
- Listar clientes
- Deshabilitar clientes
- Borrar clientes
- Revocar acceso

### RF5 - Usuarios MVP
Debe existir una gestión simple de usuarios almacenados en SQLite.
