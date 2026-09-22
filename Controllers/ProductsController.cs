using Microsoft.AspNetCore.Mvc;
using portfolio_api_aspnet.Models;

namespace portfolio_api_aspnet.Controllers;

[ApiController]
[Route("api/v1/products")]
public sealed class ProductsController : ControllerBase
{
    // Datos de ejemplo en memoria para practicar el contrato de productos.
    private static readonly List<Product> Products =
    [
        new(1, "Teclado mecánico", "Accesorios", 129.00m, 18),
        new(2, "Base USB-C", "Accesorios", 89.50m, 7),
        new(3, "Monitor de 27 pulgadas", "Pantallas", 319.00m, 12)
    ];

    [HttpGet]
    public ActionResult<IEnumerable<Product>> List([FromQuery] string? category = null)
    {
        var result = string.IsNullOrWhiteSpace(category)
            ? Products
            : Products.Where(product => product.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Product> Get(int id)
    {
        var product = Products.FirstOrDefault(item => item.Id == id);
        return product is null ? NotFound(new { message = "Producto no encontrado" }) : Ok(product);
    }

    [HttpPost]
    public ActionResult<Product> Create(CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price < 0 || request.Stock < 0)
        {
            return BadRequest(new { message = "El nombre es obligatorio y el precio y el stock no pueden ser negativos" });
        }

        var product = new Product(
            Products.Count == 0 ? 1 : Products.Max(item => item.Id) + 1,
            request.Name.Trim(),
            request.Category.Trim(),
            request.Price,
            request.Stock);
        Products.Add(product);

        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Product> Update(int id, UpdateProductRequest request)
    {
        var index = Products.FindIndex(item => item.Id == id);
        if (index < 0)
        {
            return NotFound(new { message = "Producto no encontrado" });
        }

        if (string.IsNullOrWhiteSpace(request.Name) || request.Price < 0 || request.Stock < 0)
        {
            return BadRequest(new { message = "El nombre es obligatorio y el precio y el stock no pueden ser negativos" });
        }

        var product = new Product(id, request.Name.Trim(), request.Category.Trim(), request.Price, request.Stock);
        Products[index] = product;
        return Ok(product);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var removed = Products.RemoveAll(product => product.Id == id);
        return removed == 0 ? NotFound(new { message = "Producto no encontrado" }) : NoContent();
    }
}
