namespace portfolio_api_aspnet.Models;

public sealed record Product(
    int Id,
    string Name,
    string Category,
    decimal Price,
    int Stock);

public sealed record CreateProductRequest(
    string Name,
    string Category,
    decimal Price,
    int Stock);

public sealed record UpdateProductRequest(
    string Name,
    string Category,
    decimal Price,
    int Stock);
