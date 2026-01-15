namespace RestaurantCRM.Api.Domain.Entities;

public enum OrderStatus
{
    New,
    InProgress,
    Ready,
    Served,
    Cancelled
}

public class Order
{
    public int Id { get; set; }
    public int ReservationId { get; set; }
    public Reservation Reservation { get; set; } = null!;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string? Notes { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public decimal TotalAmount => OrderItems.Sum(oi => oi.Quantity * oi.Price);
}
