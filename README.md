# AtraccionesTuristicas.Backend.LA (Render)

## Deploy en Render (Docker)

### 1) Crear el Web Service
- **Runtime**: Docker
- **Root directory**: repo raíz
- **Health check path**: `/health`

El contenedor expone `8080` y además respeta la variable `PORT` que Render inyecta.

### 2) Variables de entorno (Render)

#### Base
- `ASPNETCORE_ENVIRONMENT=Production`

#### Base de datos
- `ConnectionStrings__AtraccionesDb=<connection_string_postgres>`

#### JWT
- `JwtSettings__SecretKey=<secret_largo>`
- `JwtSettings__Issuer=<issuer>`
- `JwtSettings__Audience=<audience>`
- `JwtSettings__ExpirationMinutes=60`

#### Swagger (habilitado pero protegido)
- `Swagger__Enabled=true`
- `Swagger__ApiKey=<clave_larga_para_swagger>`

Para abrir Swagger:
- UI: `https://<tu-servicio>.onrender.com/swagger`
- Debes enviar el header `X-Swagger-Key: <Swagger__ApiKey>`

#### CORS (frontend)
En `Cors:AllowedOrigins` se permite el/los dominios del frontend.

Ejemplo (un solo frontend):
- `Cors__AllowedOrigins__0=https://<tu-frontend>.onrender.com`

Si tienes más de uno:
- `Cors__AllowedOrigins__1=https://otro-frontend.com`

## Seguridad (importante)
Este repo tenía secretos commiteados en `AtraccionesTuristicas.Backend.LA.Api/appsettings.json`. Ya se removieron del archivo y ahora deben ir por variables de entorno.

Recomendación:
- Rotar credenciales de DB y `JwtSettings__SecretKey` si estuvieron en GitHub.

