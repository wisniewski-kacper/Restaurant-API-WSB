using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantCRM.Api.Application.DTOs;
using RestaurantCRM.Api.Domain.Entities;
using RestaurantCRM.Api.Infrastructure.Data;

namespace RestaurantCRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Customer")]
public class ReservationsController : ControllerBase
{
    private readonly RestaurantDbContext _context;

    public ReservationsController(RestaurantDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<ReservationDto>>> GetReservations()
    {
        var reservations = await _context.Reservations
            .Include(r => r.Table)
            .Select(r => new ReservationDto
            {
                Id = r.Id,
                CustomerName = r.CustomerName,
                CustomerEmail = r.CustomerEmail,
                CustomerPhone = r.CustomerPhone,
                ReservationDate = r.ReservationDate,
                ReservationTime = r.ReservationTime,
                NumberOfGuests = r.NumberOfGuests,
                TableId = r.TableId,
                TableNumber = r.Table.Number,
                CreatedAt = r.CreatedAt
            })
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return Ok(reservations);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ReservationDto>> GetReservation(int id)
    {
        var reservation = await _context.Reservations
            .Include(r => r.Table)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        return Ok(new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            CustomerPhone = reservation.CustomerPhone,
            ReservationDate = reservation.ReservationDate,
            ReservationTime = reservation.ReservationTime,
            NumberOfGuests = reservation.NumberOfGuests,
            TableId = reservation.TableId,
            TableNumber = reservation.Table.Number,
            CreatedAt = reservation.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<ReservationDto>> CreateReservation([FromBody] CreateReservationDto dto)
    {
        var table = await _context.Tables.FindAsync(dto.TableId);
        if (table == null)
            return BadRequest(new { error = "Stolik nie istnieje" });

        var conflictingReservation = await _context.Reservations
            .AnyAsync(r => r.TableId == dto.TableId &&
                          r.ReservationDate == dto.ReservationDate &&
                          Math.Abs((r.ReservationTime - dto.ReservationTime).TotalMinutes) < 120);

        if (conflictingReservation)
            return BadRequest(new { error = "Ten stolik jest już zarezerwowany w tym czasie" });

        var reservation = new Reservation
        {
            CustomerName = dto.CustomerName,
            CustomerEmail = dto.CustomerEmail,
            CustomerPhone = dto.CustomerPhone,
            ReservationDate = dto.ReservationDate,
            ReservationTime = dto.ReservationTime,
            NumberOfGuests = dto.NumberOfGuests,
            TableId = dto.TableId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reservations.Add(reservation);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, new ReservationDto
        {
            Id = reservation.Id,
            CustomerName = reservation.CustomerName,
            CustomerEmail = reservation.CustomerEmail,
            CustomerPhone = reservation.CustomerPhone,
            ReservationDate = reservation.ReservationDate,
            ReservationTime = reservation.ReservationTime,
            NumberOfGuests = reservation.NumberOfGuests,
            TableId = reservation.TableId,
            TableNumber = table.Number,
            CreatedAt = reservation.CreatedAt
        });
    }
}
