using Microsoft.AspNetCore.Mvc;
using RestaurantCRM.Api.Application.DTOs;
using RestaurantCRM.Api.Application.Services;

namespace RestaurantCRM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (!_authService.ValidateCredentials(request.Role, request.Pin))
        {
            return Unauthorized(new { error = "Nieprawidłowe dane logowania" });
        }

        var token = _authService.GenerateJwtToken(request.Role);
        return Ok(new LoginResponse { Token = token, Role = request.Role });
    }
}
