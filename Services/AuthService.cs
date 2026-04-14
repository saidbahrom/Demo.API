using System.Security.Cryptography;
using Demo.API.Entities;
using Demo.API.Models;
using Demo.API.Repositories.Interface;
using Demo.API.Services.Interface;

namespace Demo.API.Services;

public class AuthService
{
    private readonly IUserRepository _repo;
    private readonly PasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshRepo;

    public AuthService(IUserRepository repo, PasswordService passwordService, ITokenService tokenService, IRefreshTokenRepository refreshRepo)
    {
        _repo = repo;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _refreshRepo = refreshRepo;
    }

    public async Task Register(RegisterDto dto)
    {
        var existingUser = await _repo.GetByUsername(dto.Username);

        if (existingUser != null)
            throw new AppException("Username already exists");

        var user = new User
        {
            Username = dto.Username
        };

        user.PasswordHash = _passwordService.Hash(user, dto.Password);

        await _repo.Add(user);
    }

    public async Task<(string accessToken, string refreshToken)> Login(LoginDto dto)
    {
        var user = await _repo.GetByUsername(dto.Username);

        if (user == null || !_passwordService.Verify(user, dto.Password, user.PasswordHash))
            throw new AppException("Invalid username or password");

        var accessToken = _tokenService.GenerateToken(user);

        var refreshToken = new RefreshToken
        {
            Token = GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = user.Id
        };

        await _refreshRepo.Add(refreshToken);
        await _refreshRepo.SaveChanges();

        return (accessToken, refreshToken.Token);
    }

    public async Task<(string accessToken, string refreshToken)> Refresh(string token)
    {
        var existing = await _refreshRepo.Get(token);

        if (existing == null || existing.IsRevoked || existing.ExpiresAt < DateTime.UtcNow)
            throw new AppException("Invalid refresh token");

        existing.IsRevoked = true;

        var newAccessToken = _tokenService.GenerateToken(existing.User);

        var newRefreshToken = new RefreshToken
        {
            Token = GenerateRefreshToken(),
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            UserId = existing.UserId
        };

        await _refreshRepo.Add(newRefreshToken);
        await _refreshRepo.SaveChanges();

        return (newAccessToken, newRefreshToken.Token);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
    
    public async Task Logout(string refreshToken)
    {
        var token = await _refreshRepo.Get(refreshToken);

        if (token != null)
        {
            token.IsRevoked = true;
            await _refreshRepo.SaveChanges();
        }
    }
}
