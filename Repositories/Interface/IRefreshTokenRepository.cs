using Demo.API.Entities;

namespace Demo.API.Repositories.Interface;

public interface IRefreshTokenRepository
{
    Task Add(RefreshToken token);
    Task<RefreshToken?> Get(string token);
    Task SaveChanges();
}