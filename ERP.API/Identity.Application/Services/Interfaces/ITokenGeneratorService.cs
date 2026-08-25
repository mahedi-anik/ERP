namespace Identity.Application.Services.Interfaces;

public interface ITokenGeneratorService
{
    string GenerateJwtToken(string userId, string[] claims, bool refreshToken);

    (bool isValid, string userId) ValidateJwtToken(string? token);
}
