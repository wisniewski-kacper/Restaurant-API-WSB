using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.Api.Application.DTOs;
using RestaurantCRM.Api.Domain.Entities;
using RestaurantCRM.Api.Infrastructure.Data;

namespace RestaurantCRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public OrdersController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderDto>>> GetOrders([FromQuery] string? status = null)
    {
        var query = _context.Orders
            .Include(o => o.Reservation)
            .ThenInclude(r => r.Table)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<OrderStatus>(status, out var orderStatus))
        {
            query = query.Where(o => o.Status == orderStatus);
        }

        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderDto
            {
                Id = o.Id,
                ReservationId = o.ReservationId,
                CustomerName = o.Reservation.CustomerName,
                TableNumber = o.Reservation.Table.Number,
                Status = o.Status.ToString(),
                CreatedAt = o.CreatedAt,
                UpdatedAt = o.UpdatedAt,
                Notes = o.Notes,
                TotalAmount = o.OrderItems.Sum(oi => oi.Quantity * oi.Price),
                Items = o.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    MenuItemId = oi.MenuItemId,
                    MenuItemName = oi.MenuItem.Name,
                    Quantity = oi.Quantity,
                    Price = oi.Price
                }).ToList()
            })
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Reservation)
            .ThenInclude(r => r.Table)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound();

        return Ok(new OrderDto
        {
            Id = order.Id,
            ReservationId = order.ReservationId,
            CustomerName = order.Reservation.CustomerName,
            TableNumber = order.Reservation.Table.Number,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Notes = order.Notes,
            TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.Price),
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                MenuItemId = oi.MenuItemId,
                MenuItemName = oi.MenuItem.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList()
        });
    }

    [HttpPost]
    [Authorize(Roles = "Customer")]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto dto)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.Id == dto.ReservationId);

        if (reservation == null)
            return BadRequest(new { error = "Rezerwacja nie istnieje" });

        if (!dto.Items.Any())
            return BadRequest(new { error = "Zamówienie musi zawierać co najmniej jedną pozycję" });

        var menuItemIds = dto.Items.Select(i => i.MenuItemId).ToList();
        var menuItems = await _context.MenuItems
            .Where(m => menuItemIds.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        if (menuItems.Count != menuItemIds.Distinct().Count())
            return BadRequest(new { error = "Niektóre pozycje menu nie istnieją" });

        var order = new Order
        {
            ReservationId = dto.ReservationId,
            Status = OrderStatus.New,
            CreatedAt = DateTime.UtcNow,
            Notes = dto.Notes,
            OrderItems = dto.Items.Select(i => new OrderItem
            {
                MenuItemId = i.MenuItemId,
                Quantity = i.Quantity,
                Price = menuItems[i.MenuItemId].Price
            }).ToList()
        };

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        await _context.Entry(order)
            .Collection(o => o.OrderItems)
            .Query()
            .Include(oi => oi.MenuItem)
            .LoadAsync();

        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, new OrderDto
        {
            Id = order.Id,
            ReservationId = order.ReservationId,
            CustomerName = reservation.CustomerName,
            TableNumber = reservation.Table.Number,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Notes = order.Notes,
            TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.Price),
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                MenuItemId = oi.MenuItemId,
                MenuItemName = oi.MenuItem.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList()
        });
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Kitchen")]
    public async Task<ActionResult<OrderDto>> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
    {
        var order = await _context.Orders
            .Include(o => o.Reservation)
            .ThenInclude(r => r.Table)
            .Include(o => o.OrderItems)
            .ThenInclude(oi => oi.MenuItem)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return NotFound();

        if (!Enum.TryParse<OrderStatus>(dto.Status, out var newStatus))
            return BadRequest(new { error = "Nieprawidłowy status" });

        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new OrderDto
        {
            Id = order.Id,
            ReservationId = order.ReservationId,
            CustomerName = order.Reservation.CustomerName,
            TableNumber = order.Reservation.Table.Number,
            Status = order.Status.ToString(),
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Notes = order.Notes,
            TotalAmount = order.OrderItems.Sum(oi => oi.Quantity * oi.Price),
            Items = order.OrderItems.Select(oi => new OrderItemDto
            {
                Id = oi.Id,
                MenuItemId = oi.MenuItemId,
                MenuItemName = oi.MenuItem.Name,
                Quantity = oi.Quantity,
                Price = oi.Price
            }).ToList()
        });
    }
}
