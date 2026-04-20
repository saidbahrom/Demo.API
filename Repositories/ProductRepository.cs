using Demo.API.Entities;
using Demo.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Demo.API.Repositories;

public class ProductRepository: IProductRepository
{
    private readonly DbContext _context;
    protected readonly DbSet<Product> _dbSet;

    public ProductRepository(DbContext context)
    {
        _context = context;
        _dbSet = _context.Set<Product>();
    }

    public virtual async Task<Product> GetById(int id) => await _dbSet.FindAsync(id);
    public virtual IEnumerable<Product> GetAll() => _dbSet.ToList();

    public async Task<Product> Add(Product product)
    {
        var result = await _dbSet.AddAsync(product);
        return result.Entity;
    }

    public void Update(Product product)
    {
        _dbSet.Update(product);
    }

    public async Task Delete(int id)
    {
        var product = await GetById(id);
        if (product != null)
        {
            _dbSet.Remove(product);
        }
    }

    public int SaveChanges() => _context.SaveChanges();
    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();
}
