using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using InventoryService.Data;
using InventoryService.Models;
using Shared.DTOs;

namespace InventoryService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly InventoryDbContext _db;
    public ProductsController(InventoryDbContext db) => _db = db;

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
    {
        var p = new Product
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Quantity = dto.Quantity
        };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.Products.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var p = await _db.Products.FindAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpGet("{id}/availability")]
    public async Task<IActionResult> CheckAvailability(Guid id, [FromQuery] int quantity)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        return Ok(new { available = p.Quantity >= quantity, quantityAvailable = p.Quantity });
    }

    // Chamado pelo consumer RabbitMQ
    public async Task<bool> DecreaseStock(Guid productId, int quantity)
    {
        var p = await _db.Products.FindAsync(productId);
        if (p == null || p.Quantity < quantity) return false;
        p.Quantity -= quantity;
        await _db.SaveChangesAsync();
        return true;
    }
}
