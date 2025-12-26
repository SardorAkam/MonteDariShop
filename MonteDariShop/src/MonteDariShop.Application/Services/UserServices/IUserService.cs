using MonteDariShop.Application.Dtos.UserDtos;

namespace MonteDariShop.Application.Services.UserServices;

public interface IUserService
{
    Task<ICollection<UserDto>> GetAllAsync();
    Task<UserDto> GetByIdAsync(long userId);
    Task DeleteAsync(long userId);
    Task UpdateAsync(long userId, UserDto userDto);
}