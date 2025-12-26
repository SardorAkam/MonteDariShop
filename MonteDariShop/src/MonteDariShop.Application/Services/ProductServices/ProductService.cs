using MonteDariShop.Application.CustomExceptions;
using MonteDariShop.Application.Dtos.PrdouctDtos;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Application.Services.ProductServices;

public class ProductService : IProductService
{
    // in this file i wrote CRUD services for Products


    // injecting product repository using controler
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }
    public async Task<long> AddAsync(ProductCreatingDto productCreatingDto)  // Adding\creating new Product 
    {
        var product = new Product // converting from dto to Entity
        {
            ProductName = productCreatingDto.ProductName,
            ProductDescription = productCreatingDto.ProductDescription,
            ProductPrice = productCreatingDto.ProductPrice,
            CategoryId = productCreatingDto.CategoryId
        };

        await _repo.InsertAsync(product);
        await _repo.SaveChangesAsync();
        return product.CategoryId;
    }

    public async Task DeleteAsync(long productId)// finding and deleting the Product
    {
        var product = await _repo.SelectByIdAsync(productId);// Finding exact product by id

        if (product is null) throw new ProductNotFoundException("Product not found"); // Throwing Exception if product is null

        _repo.Remove(product);
        await _repo.SaveChangesAsync();
    }

    public async Task<ICollection<ProductGetDto>> GetAllAsync() // Geting all Products , converting them to dtos and returning
    {
        var products = await _repo.SelectAllAsync();// getting all Products

        var dtos = products.Select(p => new ProductGetDto// converting products to dtos and making list
        {
            ProductName = p.ProductName,
            ProductDescription = p.ProductDescription,
            ProductPrice = p.ProductPrice
        }).ToList();

        return dtos;
    }

    public async Task<ProductGetDto> GetByIdAsync(long productId)
    {
        var product = await _repo.SelectByIdAsync(productId);

        var dto = new ProductGetDto
        {
            ProductName = product.ProductName,
            ProductDescription = product.ProductDescription,
            ProductPrice = product.ProductPrice
        };

        return dto;
    }

    public ICollection<ProductGetDto> GetPagenated(int skip, int take)
    {
        var query = _repo.SelectWithFilter();

        if (skip < 0)
        {
            skip = 0;
        }

        if (take > 20 || take < 0)
        {
            take = 10;
        }
        query = query.Skip(skip).Take(take);

        var products = query.ToList();
        var dtos = products.Select(p => new ProductGetDto
        {
            ProductName = p.ProductName,
            ProductDescription = p.ProductDescription,
            ProductPrice = p.ProductPrice
        }).ToList();

        return dtos;
    }

    public async Task UpdateAsync(long productId, ProductCreatingDto productCreatingDto)
    {
        var product = await _repo.SelectByIdAsync(productId);// Finding exact product by id

        if (product is null) throw new ProductNotFoundException("Product not found"); // Throwing Exception if product is null

        _repo.Update(product);
        await _repo.SaveChangesAsync();
    }
}
