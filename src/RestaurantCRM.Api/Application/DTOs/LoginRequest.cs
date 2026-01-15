namespace RestaurantCRM.Api.Application.DTOs;

public class LoginRequest
{
    public string Role { get; set; } = string.Empty;
    public string Pin { get; set; } = string.Empty;
}
