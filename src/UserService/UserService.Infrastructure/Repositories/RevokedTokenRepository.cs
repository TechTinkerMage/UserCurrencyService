using Microsoft.EntityFrameworkCore;
using UserService.Domain.Entities;
using UserService.Domain.Interfaces;
using UserService.Infrastructure.Data;

namespace UserService.Infrastructure.Repositories;

public class RevokedTokenRepository : IRevokedTokenRepository
{
    private readonly UserDbContext _context;

    public RevokedTokenRepository(UserDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(string jti, DateTime expiresAt)
    {
        _context.RevokedTokens.Add(new RevokedToken
        {
            Jti = jti,
            ExpiresAt = expiresAt
        });
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsRevokedAsync(string jti)
    {
        return await _context.RevokedTokens.AnyAsync(t => t.Jti == jti);
    }
}
