using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MonteDariShop.Application.Services.AuthService;
using MonteDariShop.Application.Services.AuthService.HelperServices;
using MonteDariShop.Application.Services.CategoryService;
using MonteDariShop.Application.Services.ProductServices;
using MonteDariShop.Application.Services.UserServices;
using MonteDariShop.Application.Validators;

namespace MonteDariShop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddSingleton<JwtSettings>();

        services.AddValidatorsFromAssemblyContaining<UserCreateDtoValidator>();
        return services;
    }
}


