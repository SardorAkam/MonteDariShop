using MonteDariShop.Application.Dtos.PrdouctDtos;

namespace MonteDariShop.Application.Services.ProductServices;

public interface IProductService
{
    Task<long> AddAsync(ProductCreatingDto productCreatingDto);
    Task<ICollection<ProductGetDto>> GetAllAsync();
    Task<ProductGetDto> GetByIdAsync(long productId);
    Task DeleteAsync(long productId);
    Task UpdateAsync(long productId, ProductCreatingDto productCreatingDto);
    ICollection<ProductGetDto> GetPagenated(int skip, int take);
}