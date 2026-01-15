using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.Api.Application.DTOs;
using RestaurantCRM.Api.Infrastructure.Data;

namespace RestaurantCRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TablesController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public TablesController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<TableDto>>> GetTables()
    {
        var tables = await _context.Tables
            .Select(t => new TableDto
            {
                Id = t.Id,
                Number = t.Number,
                Capacity = t.Capacity,
                IsAvailable = t.IsAvailable
            })
            .ToListAsync();

        return Ok(tables);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TableDto>> GetTable(int id)
    {
        var table = await _context.Tables.FindAsync(id);
        if (table == null)
            return NotFound();

        return Ok(new TableDto
        {
            Id = table.Id,
            Number = table.Number,
            Capacity = table.Capacity,
            IsAvailable = table.IsAvailable
        });
    }
}
