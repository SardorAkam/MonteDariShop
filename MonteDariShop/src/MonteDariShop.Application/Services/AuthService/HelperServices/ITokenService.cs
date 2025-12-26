using MonteDariShop.Application.Dtos.AuthDtos;
using System.Security.Claims;

namespace MonteDariShop.Application.Services.AuthService.HelperServices;

public interface ITokenService
{
    public string GenerateToken(UserTokenDto user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
