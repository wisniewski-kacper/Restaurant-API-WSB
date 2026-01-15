namespace RestaurantCRM.Api.Application.DTOs;

public class TableDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; }
}
