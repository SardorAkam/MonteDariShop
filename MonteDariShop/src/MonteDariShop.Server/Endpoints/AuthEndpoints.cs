using MonteDariShop.Application.Dtos.AuthDtos;
using MonteDariShop.Application.Dtos.UserDtos;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Application.Services.AuthService;

namespace MonteDariShop.Server.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/login", Login);
        group.MapPost("/sign-up", SignUp);
        group.MapPost("/refresh-token", RefreshToken);
    }

    // -------------------- LOGIN --------------------
    private static async Task<IResult> Login(
        LoginDto loginDto,
        IAuthService authService)
    {
        var result = await authService.LoginAsync(loginDto);
        return Results.Ok(result);
    }

    // -------------------- SIGN UP --------------------
    private static async Task<IResult> SignUp(
        UserCreateDto userCreateDto,
        IAuthService authService)
    {
        var userId = await authService.SignUpAsync(userCreateDto);
        return Results.Created($"/users/{userId}", null);
    }

    // -------------------- REFRESH TOKEN --------------------
    private static async Task<IResult> RefreshToken(
        RefreshTokenDto refreshTokenDto,
        IAuthService authService)
    {
        var result = await authService.RefreshTokenAsync(refreshTokenDto);
        return Results.Ok(result);
    }
}
