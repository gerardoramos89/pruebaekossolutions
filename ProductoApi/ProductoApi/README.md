# Productos API – Prueba Técnica Backend .NET

## Cómo ejecutar
1. Clonar el repositorio
2. Ejecutar: `dotnet run`
3. Abrir Swagger: `https://localhost:5001/swagger`
4. Login: POST `/api/auth/login` con:
   ```json
   { "username": "admin", "password": "1234" }