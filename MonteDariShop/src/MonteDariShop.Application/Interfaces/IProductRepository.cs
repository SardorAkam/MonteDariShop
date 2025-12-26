using MonteDariShop.Application.Dtos.Category;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Application.Interfaces;

public interface IProductRepository
{
    Task InsertAsync(Product product);
    Task<Product> SelectByIdAsync(long productId);
    IQueryable<Product> SelectWithFilter();
    Task<ICollection<Product>> SelectAllAsync();
    void Remove(Product product);
    void Update(Product product);
    Task SaveChangesAsync();
    
}
