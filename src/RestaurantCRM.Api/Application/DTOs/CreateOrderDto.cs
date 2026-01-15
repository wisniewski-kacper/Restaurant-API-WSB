namespace RestaurantCRM.Api.Application.DTOs;

public class CreateOrderDto
{
    public int ReservationId { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemDto> Items { get; set; } = new();
}

public class CreateOrderItemDto
{
    public int MenuItemId { get; set; }
    public int Quantity { get; set; }
}
