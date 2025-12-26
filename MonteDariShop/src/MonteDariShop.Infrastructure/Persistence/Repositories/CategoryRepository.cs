using Microsoft.EntityFrameworkCore;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly MonteDariDbContext _context;
    public CategoryRepository(MonteDariDbContext context)
    {
        _context = context;
    }
    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }

    public async Task InsertAsync(Category category)
    {
        await _context.Categories.AddAsync(category);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<ICollection<Category>> SelectAllAsync()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category?> SelectByIdAsync(long categoryId)
    {
        return await _context.Categories.FirstOrDefaultAsync(c => c.CategoryId == categoryId);
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
    }

    public IQueryable<Category> SelectWithFilter()
    {
        return _context.Categories;
    }
}
