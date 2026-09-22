# API de productos con ASP.NET Core

API REST de inventario construida con ASP.NET Core y C# para un portafolio profesional.

## Incluye

- Endpoints REST versionados en `/api/v1/products`.
- Operaciones de listado, consulta, alta, edición y eliminación.
- Filtro por categoría.
- Validación de precio, stock y nombre.
- OpenAPI disponible en `/openapi/v1.json` durante el desarrollo.
- Almacenamiento en memoria para una ejecución sencilla.

## Ejecutar

```powershell
dotnet run
```

La API quedará disponible en `http://localhost:5295` o en el puerto indicado por la CLI.

## Ejemplos

```powershell
Invoke-RestMethod http://localhost:5295/api/v1/products
Invoke-RestMethod -Method Post http://localhost:5295/api/v1/products -ContentType 'application/json' -Body '{"name":"Soporte para portátil","category":"Accesorios","price":49.90,"stock":20}'
```

## Contrato principal

Los nombres de propiedades JSON (`id`, `name`, `category`, `price` y `stock`) y la ruta REST se conservan en inglés para mantener compatibilidad con consumidores existentes. La documentación, los datos de ejemplo y los mensajes dirigidos al usuario están en español.
