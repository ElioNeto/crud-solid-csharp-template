using MyProject.Application.DTOs;
using MyProject.Application.Interfaces;
using MyProject.Domain.Entities;
using MyProject.Domain.Interfaces;

namespace MyProject.Application.Services;

public class ProductService 
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProductResponse> CreateAsync(ProductRequest request)
    {
        var product = new Product(Guid.NewGuid().ToString(), request.Name, request.Price);
        await _repository.SaveAsync(product);
        return new ProductResponse(product.Id, product.Name, product.Price);
    }
}
