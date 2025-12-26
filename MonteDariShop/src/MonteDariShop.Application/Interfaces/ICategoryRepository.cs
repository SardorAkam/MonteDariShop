using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Application.Interfaces;

public interface ICategoryRepository
{
    Task InsertAsync(Category category);
    Task<Category?> SelectByIdAsync(long categoryId);
    Task<ICollection<Category>> SelectAllAsync();
    IQueryable<Category> SelectWithFilter();
    void Remove(Category category);
    void Update(Category category);
    Task SaveChangesAsync();

}
