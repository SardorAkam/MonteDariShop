using Microsoft.EntityFrameworkCore;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MonteDariDbContext _context;
    public ProductRepository(MonteDariDbContext context)
    {
        _context = context;
    }

    public void Remove(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task InsertAsync(Product product)
    {
        await _context.Products.AddAsync(product);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<ICollection<Product>> SelectAllAsync()
    {
        var products = await _context.Products.ToListAsync();
        return products;
    }

    public async Task<Product> SelectByIdAsync(long productId)
    {
        return await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
    }


    public void Update(Product product)
    {
        _context.Products.Update(product);
    }

    public IQueryable<Product> SelectWithFilter()
    {
        return _context.Products;
    }
}
