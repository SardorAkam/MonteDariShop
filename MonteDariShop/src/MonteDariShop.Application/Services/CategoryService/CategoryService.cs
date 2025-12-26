using MonteDariShop.Application.CustomExceptions;
using MonteDariShop.Application.Dtos.Category;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;
using System.Xml.XPath;

namespace MonteDariShop.Application.Services.CategoryService;

public class CategoryService : ICategoryService
{
    // in this file i wrote CRUD services for Categories


    // injecting category repository using controler
    private readonly ICategoryRepository _repo;
    public CategoryService(ICategoryRepository repo)
    {
        _repo = repo;
    }

    public async Task<long> AddAsync(CategoryDto categoryDto)  // Adding\creating new Category 
    {
        var category = new Category // converting from dto to Entity
        {
            CategoryName = categoryDto.CategoryName
        };

        await _repo.InsertAsync(category);
        await _repo.SaveChangesAsync();
        return category.CategoryId;
    }

    public async Task DeleteAsync(long categoryId) // finding and deleting the category
    {
        var category = await _repo.SelectByIdAsync(categoryId);// Finding exact category by id

        if (category is null) throw new CategoryNotFoundException("Category not found"); // Throwing Excetion if category is null

        _repo.Remove(category);
        await _repo.SaveChangesAsync();
    }

    public async Task<ICollection<Category>> GetAllAsync() // Geting all categories and returning
    {
        var categories = await _repo.SelectAllAsync();// getting all categories

        return categories;
    }

    public async Task<Category> GetByIdAsync(long categoryId)
    {
        var category = await _repo.SelectByIdAsync(categoryId);

        return category;
    }

    public ICollection<Category> GetPagenated(int skip, int take)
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

        var categories = query.ToList();

        return categories;
    }

    public async Task UpdateAsync(long categoryId, CategoryDto categoryDto)
    {
        var category = await _repo.SelectByIdAsync(categoryId);// Finding exact category by id

        if (category is null) throw new CategoryNotFoundException("Category not found"); // Throwing Excetion if category is null

        _repo.Update(category);
        await _repo.SaveChangesAsync();
    }
}
