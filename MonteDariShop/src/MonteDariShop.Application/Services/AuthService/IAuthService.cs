using MonteDariShop.Application.Dtos.AuthDtos;
using MonteDariShop.Application.Dtos.UserDtos;

namespace MonteDariShop.Application.Services.AuthService;

public interface IAuthService
{
    public Task<long> SignUpAsync(UserCreateDto userCreateDto);
    public Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    public Task<LoginResponseDto> RefreshTokenAsync(RefreshTokenDto refreshTokenDto);
}