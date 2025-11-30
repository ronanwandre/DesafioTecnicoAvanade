using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;
using Shared.DTOs;
using Shared.Messages;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly OrderDbContext _db;
    private readonly InventoryClient _inventoryClient;
    private readonly MessagePublisher _publisher;

    public OrdersController(OrderDbContext db, InventoryClient inv, MessagePublisher pub)
    {
        _db = db;
        _inventoryClient = inv;
        _publisher = pub;
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
    {
        // 1) Validar estoque
        foreach (var it in dto.Items)
        {
            var (available, qty) = await _inventoryClient.CheckAvailabilityAsync(it.ProductId, it.Quantity);
            if (!available)
                return BadRequest($"Produto {it.ProductId} sem estoque suficiente. Disponível: {qty}");
        }

        // 2) Criar Pedido
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = dto.CustomerId,
            CreatedAt = DateTime.UtcNow,
            Status = "Pending",
            Items = dto.Items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };

        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // 3) Publicar evento
        var ev = new OrderCreatedEvent(
            order.Id,
            order.CustomerId,
            order.CreatedAt,
            order.Items.Select(i => new OrderCreatedItem(
                i.ProductId,
                i.Quantity,
                i.UnitPrice
            )).ToList()
        );

        _publisher.PublishOrderCreated(ev);

        return Ok(new { order.Id });
    }
}


