using Microsoft.EntityFrameworkCore;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MonteDariDbContext _context;

    public UserRepository(MonteDariDbContext context)
    {
        _context = context;
    }
    public void Remove(User user)
    {
        _context.Users.Remove(user);
    }

    public async Task<User?> SelectByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> SelectByIdAsync(long userId)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
    }

    public async Task<User?> SelectByUserNameAsync(string userName)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.UserName == userName);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<ICollection<User>> SelectAllAsync()
    {
        return await _context.Users.ToListAsync();
    }

    public async Task<long> InsertAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user.UserId;
    }

    public async Task<bool> CheckUserExistance(long userId)
    {
        return await _context.Users.AnyAsync(x => x.UserId == userId);
    }
}
