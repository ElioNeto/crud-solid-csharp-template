namespace MyProject.Application.DTOs;
public record ProductRequest(string Name, decimal Price);

namespace MyProject.Application.DTOs;
public record ProductResponse(string Id, string Name, decimal Price);
