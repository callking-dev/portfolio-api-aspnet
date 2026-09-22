# Portfolio Products API

API REST de inventario construida con ASP.NET Core y C# para el portafolio profesional.

## Incluye

- Endpoints REST versionados en `/api/v1/products`.
- Operaciones de listado, consulta, alta, edicion y eliminacion.
- Filtro por categoria.
- Validacion de precio, stock y nombre.
- OpenAPI disponible en `/openapi/v1.json` en desarrollo.
- Almacenamiento en memoria para una ejecucion sencilla.

## Ejecutar

```powershell
dotnet run
```

La API quedara disponible en `http://localhost:5000` o el puerto indicado por la CLI.

## Ejemplos

```powershell
Invoke-RestMethod http://localhost:5000/api/v1/products
Invoke-RestMethod -Method Post http://localhost:5000/api/v1/products -ContentType 'application/json' -Body '{"name":"Laptop stand","category":"Accessories","price":49.90,"stock":20}'
```
