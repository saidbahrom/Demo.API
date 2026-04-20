using Demo.API.Entities;
using Demo.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Demo.API.Services;

public class ProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<Product> Add(Product product) {
        var result = await _repo.Add(product);
        await _repo.SaveChangesAsync();
        return result;
    }
    public void Update(Product product) => _repo.Update(product);
    public async Task Delete(int id) => await _repo.Delete(id);
    public async Task<Product> GetById(int id) => await _repo.GetById(id);
    public IEnumerable<Product> GetAll() => _repo.GetAll();
}
