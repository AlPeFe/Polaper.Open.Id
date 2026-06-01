# Plan MVP

## Orden de implementación

### 1. AuthServer base
- Configurar OpenIddict
- Configurar EF Core + SQLite
- Crear schema inicial

### 2. Usuarios MVP
- Tabla Users simple
- Login básico contra SQLite

### 3. Authorization Code + PKCE
- Configurar /authorize
- Configurar /token
- Flujo web funcional

### 4. API protegida
- JWT Bearer validation
- Endpoint protegido de prueba

### 5. Client Credentials (M2M)
- Registro de clients en OpenIddict
- Emisión de tokens M2M

### 6. Admin Panel
- Crear usuarios
- Crear clients
- Listar clients
- Deshabilitar / eliminar clients
- Revocar accesos
