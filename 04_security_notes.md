# Consideraciones de seguridad

## MVP (mínimo aceptable)
- Passwords almacenados con hash seguro
- HTTPS obligatorio en entorno real
- PKCE habilitado para flujos web
- Client secrets almacenados de forma segura

## Riesgos a evitar
- No usar Password Flow en producción
- No exponer client_secret en UI tras creación
- No mezclar autenticación de admin panel con OAuth flows
- No almacenar tokens manualmente

## Evolución futura
- MFA para admin panel
- Rotación de secrets
- Auditoría de eventos
- Revocación centralizada de tokens
