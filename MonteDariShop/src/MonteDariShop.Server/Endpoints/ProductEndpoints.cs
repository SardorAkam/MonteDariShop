using MonteDariShop.Application.Dtos.PrdouctDtos;
using MonteDariShop.Application.Services.ProductServices;

namespace MonteDariShop.Server.Endpoints;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/products");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:long}", GetById);
        group.MapGet("/paged", GetPaginated);

        group.MapPost("/", Create);
        group.MapPut("/{id:long}", Update);
        group.MapDelete("/{id:long}", Delete);
    }

    private static async Task<IResult> GetAll(IProductService service)
    {
        var products = await service.GetAllAsync();
        return Results.Ok(products);
    }

    private static async Task<IResult> GetById(long id, IProductService service)
    {
        var product = await service.GetByIdAsync(id);
        return Results.Ok(product);
    }

    private static IResult GetPaginated(int skip, int take, IProductService service)
    {
        var products = service.GetPagenated(skip, take);
        return Results.Ok(products);
    }

    private static async Task<IResult> Create(
        ProductCreatingDto dto,
        IProductService service)
    {
        var categoryId = await service.AddAsync(dto);
        return Results.Created($"/products/{categoryId}", null);
    }

    private static async Task<IResult> Update(
        long id,
        ProductCreatingDto dto,
        IProductService service)
    {
        await service.UpdateAsync(id, dto);
        return Results.NoContent();
    }

    private static async Task<IResult> Delete(
        long id,
        IProductService service)
    {
        await service.DeleteAsync(id);
        return Results.NoContent();
    }
}
