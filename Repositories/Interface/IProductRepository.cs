using Demo.API.Entities;

namespace Demo.API.Repositories.Interface;

public interface IProductRepository
{
        Task<Product> GetById(int id);
        IEnumerable<Product> GetAll();
        Task<Product> Add(Product product);
        void Update(Product product);
        Task Delete(int id);
        int SaveChanges();
        Task<int> SaveChangesAsync();
}
