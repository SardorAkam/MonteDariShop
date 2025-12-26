using MonteDariShop.Application.Dtos.Category;
using MonteDariShop.Application.Services.CategoryService;

namespace MonteDariShop.Server.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/categories");

        group.MapGet("/", GetAll);
        group.MapGet("/{id:long}", GetById);
        group.MapGet("/paged", GetPaginated);

        group.MapPost("/", Create);
        group.MapPut("/{id:long}", Update);
        group.MapDelete("/{id:long}", Delete);
    }

    private static async Task<IResult> GetAll(ICategoryService service)
    {
        var categories = await service.GetAllAsync();
        return Results.Ok(categories);
    }

    private static async Task<IResult> GetById(long id, ICategoryService service)
    {
        var category = await service.GetByIdAsync(id);
        return Results.Ok(category);
    }

    private static IResult GetPaginated(int skip, int take, ICategoryService service)
    {
        var categories = service.GetPagenated(skip, take);
        return Results.Ok(categories);
    }

    private static async Task<IResult> Create(
        CategoryDto dto,
        ICategoryService service)
    {
        var categoryId = await service.AddAsync(dto);
        return Results.Created($"/categories/{categoryId}", null);
    }

    private static async Task<IResult> Update(
        long id,
        CategoryDto dto,
        ICategoryService service)
    {
        await service.UpdateAsync(id, dto);
        return Results.NoContent();
    }

    private static async Task<IResult> Delete(
        long id,
        ICategoryService service)
    {
        await service.DeleteAsync(id);
        return Results.NoContent();
    }
}
