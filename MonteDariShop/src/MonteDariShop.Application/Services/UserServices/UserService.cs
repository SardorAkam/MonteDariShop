using MonteDariShop.Application.CustomExceptions;
using MonteDariShop.Application.Dtos.UserDtos;
using MonteDariShop.Application.Interfaces;

namespace MonteDariShop.Application.Services.UserServices;

public class UserService : IUserService
{
    // in this file i wrote CRUD services for Users


    // injecting User repository using constructor
    private readonly IUserRepository _repo;
    public UserService(IUserRepository repo)
    {
        _repo = repo;
    }
    public async Task DeleteAsync(long userId)
    {
        var user = await _repo.SelectByIdAsync(userId);// Finding exact user by id

        if (user is null) throw new UserNotFoundException($"User with {userId} id not found "); // Throwing Excetion if user is null

        _repo.Remove(user);
        await _repo.SaveChangesAsync();
    }

    public async Task<ICollection<UserDto>> GetAllAsync() // Geting all Users, converting them to dtos and returning
    {
        var users = await _repo.SelectAllAsync();// getting all Users

        var dtos = users.Select(u => new UserDto// converting Users to dtos and making list
        {
            UserName = u.UserName,
            FirstName = u.FirstName,
            LastName = u.LastName,
            Email = u.Email,
            PhoneNumber = u.PhoneNumber

        }).ToList();

        return dtos;
    }

    public async Task<UserDto> GetByIdAsync(long userId)
    {
        var user = await _repo.SelectByIdAsync(userId);

        var dto = new UserDto
        {
            UserName = user.UserName,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber

        };

        return dto;
    }

    public async Task UpdateAsync(long userId, UserDto userDto)
    {
        var user = await _repo.SelectByIdAsync(userId);// Finding exact user by id

        if (user is null) throw new UserNotFoundException($"User with {userId} id not found "); // Throwing Excetion if user is null

        _repo.Update(user);
        await _repo.SaveChangesAsync();
    }
}
