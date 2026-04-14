using Demo.API.Entities;

namespace Demo.API.Repositories.Interface;

public interface IUserRepository
{
    Task<User?> GetByUsername(string username);
    Task Add(User user);
}