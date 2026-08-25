using Base.Domain.Entities.System;
using Identity.Application.Services.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Identity.Application.Services;

public class TokenGeneratorService(IOptions<AppSettings> appSettings) : ITokenGeneratorService
{
    private readonly AppSettings _appSettings = appSettings.Value;

    public string GenerateJwtToken(string userId, string[] userClaimNames, bool refreshToken)
    {
        var issuer = _appSettings.Issuer;
        var audience = _appSettings.Audience;
        var key = _appSettings.Secret;

        var lifeTime = refreshToken ? Convert.ToInt32(_appSettings.RefreshTokenLifetimeInMinute) : Convert.ToInt32(_appSettings.AccessTokenLifetimeInMinute);

        var keyBytes = Encoding.ASCII.GetBytes(key);

        var claims = new List<Claim>
        {
            new Claim("Id", userId.ToString())
        };

        var claim = new Claim("Permissions", userClaimNames != null && userClaimNames.Any() ? string.Join(",", userClaimNames) : "");
        claims.Add(claim);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(lifeTime),
            Issuer = issuer,
            Audience = audience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        var jwtToken = tokenHandler.WriteToken(token);

        return jwtToken;
    }

    public (bool isValid, string userId) ValidateJwtToken(string? token)
    {
        //if (token.IsNullOrBlank())
        //    return 0;
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var issuer = _appSettings.Issuer;
            var audience = _appSettings.Audience;
            var key = _appSettings.Secret;
            var keyBytes = Encoding.ASCII.GetBytes(key);

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidIssuer = issuer,
                ValidAudience = audience,
                IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ClockSkew = TimeSpan.Zero, // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                                           //LifetimeValidator = (notBefore, expires, token, param) => expires > DateTime.UtcNow

            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var userId = jwtToken.Claims.First(x => x.Type == "Id").Value;

            // return user id from JWT token if validation successful
            return (true, userId);
        }
        catch (Exception ex)
        {
            return (false, "");
        }
    }
}
