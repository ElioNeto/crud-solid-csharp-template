using MyProject.Domain.Entities;

namespace MyProject.Domain.Interfaces;

public interface IProductRepository
{
    Task<Product> GetByIdAsync(string id);
    Task SaveAsync(Product product);
    Task<IEnumerable<Product>> GetAllAsync();
}
