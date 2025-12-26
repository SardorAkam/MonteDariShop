using Microsoft.EntityFrameworkCore;
using MonteDariShop.Application.Interfaces;
using MonteDariShop.Domain.Entities;

namespace MonteDariShop.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly MonteDariDbContext _context;

    public RefreshTokenRepository(MonteDariDbContext context)
    {
        _context = context;
    }

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
    {
        await _context.RefreshTokens.AddAsync(refreshToken);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveRefreshTokenAsync(string token)
    {
        var rToken = await _context.RefreshTokens.FirstOrDefaultAsync(t => t.Token == token);

        _context.RefreshTokens.Remove(rToken);
        await _context.SaveChangesAsync();
    }

    public async Task<RefreshToken> SelectRefreshTokenAsync(string refreshToken, long userId)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == refreshToken && rt.UserId == userId);
    }
}
