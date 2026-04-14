using Demo.API.Entities;
using Demo.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Demo.API.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _context;

    public RefreshTokenRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task Add(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
    }

    public async Task<RefreshToken?> Get(string token)
    {
        return await _context.RefreshTokens
            .Include(r => r.User)
            .FirstOrDefaultAsync(r => r.Token == token);
    }

    public async Task SaveChanges()
    {
        await _context.SaveChangesAsync();
    }
}