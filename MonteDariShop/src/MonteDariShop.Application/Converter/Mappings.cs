using MonteDariShop.Application.Dtos.UserDtos;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Application.Converter;

public static class Mappings
{
    public static UserDto ConvertToUserGetDto(User user)
    {
        return new UserDto()
        {
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
        };
    }
    public static User ConvertToUser(UserCreateDto userCreateDto)
    {
        return new User()
        {
            FirstName = userCreateDto.FirstName,
            LastName = userCreateDto.LastName,
            Email = userCreateDto.Email,
            Password = userCreateDto.Password,
            UserName = userCreateDto.UserName,
            PhoneNumber = userCreateDto.PhoneNumber
        };
    }

}
