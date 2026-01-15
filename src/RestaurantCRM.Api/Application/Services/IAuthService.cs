namespace RestaurantCRM.Api.Application.Services;

public interface IAuthService
{
    string GenerateJwtToken(string role);
    bool ValidateCredentials(string role, string pin);
}
