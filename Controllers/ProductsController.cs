using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApiJwtLab.DTO;
using WebApiJwtLab.Models;

namespace WebApiJwtLab.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private static List<Product> _products = new List<Product>();
    private static int _nextId = 1;

    [HttpGet]
    public IActionResult GetAll() // публичный метод
    {
        return Ok(_products);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id) // публичный метод
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();
        return Ok(product);
    }

    [Authorize]
    [HttpPost]
    public IActionResult Create(ProductDto productDto)
    {
        var product = new Product
        {
            Id = _nextId++,
            Name = productDto.Name,
            Price = productDto.Price
        };
        _products.Add(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [Authorize]
    [HttpPut("{id}")]
    public IActionResult Update(int id, ProductDto productDto)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        product.Name = productDto.Name;
        product.Price = productDto.Price;
        return NoContent();
    }

    [Authorize]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
            return NotFound();

        _products.Remove(product);
        return NoContent();
    }
}