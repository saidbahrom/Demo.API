using Demo.API.Entities;

namespace Demo.API.Services.Interface;

public interface ITokenService
{
    string GenerateToken(User user);
}