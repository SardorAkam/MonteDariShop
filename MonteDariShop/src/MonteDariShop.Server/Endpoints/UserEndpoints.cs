using MonteDariShop.Application.Dtos.UserDtos;
using MonteDariShop.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using MonteDariShop.Application.Services.UserServices;

namespace MonteDariShop.Server.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:long}", GetById);
        group.MapPut("/{id:long}", Update);
        group.MapDelete("/{id:long}", Delete);
    }

    private static async Task<IResult> GetAll(IUserService service)
    {
        var users = await service.GetAllAsync();
        return Results.Ok(users);
    }

    private static async Task<IResult> GetById(long id, IUserService service)
    {
        var user = await service.GetByIdAsync(id);
        return Results.Ok(user);
    }

    private static async Task<IResult> Update(
        long id,
        UserDto dto,
        IUserService service)
    {
        await service.UpdateAsync(id, dto);
        return Results.NoContent();
    }

    private static async Task<IResult> Delete(long id, IUserService service)
    {
        await service.DeleteAsync(id);
        return Results.NoContent();
    }
}