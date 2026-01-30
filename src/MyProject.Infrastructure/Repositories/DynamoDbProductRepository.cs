using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Infrastructure.Repositories;

public class DynamoDbProductRepository : IProductRepository
{
    // Implementação simulada para o boilerplate
    public async Task<Product> GetByIdAsync(string id) => await Task.FromResult(new Product(id, "Sample", 10));
    public async Task SaveAsync(Product product) => await Task.CompletedTask;
    public async Task<IEnumerable<Product>> GetAllAsync() => await Task.FromResult(new List<Product>());
}
