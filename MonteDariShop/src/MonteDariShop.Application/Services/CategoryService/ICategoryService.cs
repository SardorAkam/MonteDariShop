using MonteDariShop.Application.Dtos.Category;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Application.Services.CategoryService;

public interface ICategoryService
{
    Task<long> AddAsync(CategoryDto categoryDto);
    Task<ICollection<Category>> GetAllAsync();
    Task<Category> GetByIdAsync(long categoryId);
    Task DeleteAsync(long categoryId);
    Task UpdateAsync(long categoryId, CategoryDto categoryDto);
    ICollection<Category> GetPagenated(int skip, int take);
}